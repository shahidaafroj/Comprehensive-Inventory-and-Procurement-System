using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class DepartmentController : ControllerBase
    {
        private readonly IGenericRepository<Department> _departmentRepo;

        public DepartmentController(IGenericRepository<Department> departmentRepo)
        {
            _departmentRepo = departmentRepo;
        }

        [HttpGet("GetDepartments")]
        public async Task<IActionResult> GetAll()
        {
            var departments = await _departmentRepo.GetAllAsync();
            return Ok(departments);
        }

        [HttpGet("GetDepartmentById/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var department = await _departmentRepo.GetByIdAsync(id);
            if (department == null) return NotFound();
            return Ok(department);
        }

        [HttpPost("InsertDepartment")]
        public async Task<IActionResult> Create([FromBody] Department department)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool isDuplicate = await _departmentRepo.IsDuplicateAsync(
                    d => d.DepartmentName == department.DepartmentName);

            if (isDuplicate)
            {
                return Conflict("Department with this name already exists.");
            }

            await _departmentRepo.AddAsync(department);
            await _departmentRepo.SaveAsync();
            return CreatedAtAction(nameof(Get), new { id = department.DepartmentId }, department);
        }

        [HttpPut("UpdateDepartment/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Department department)
        {
            var existing = await _departmentRepo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            // Only check for duplicates if the name is actually changing
            if (existing.DepartmentName != department.DepartmentName)
            {
                bool isDuplicate = await _departmentRepo.IsDuplicateAsync(
                    c => c.DepartmentName == department.DepartmentName,
                    id);

                if (isDuplicate)
                {
                    return Conflict("Another department with this name already exists.");
                }
            }

            existing.DepartmentName = department.DepartmentName;
            existing.Remarks = department.Remarks;

            _departmentRepo.Update(existing);
            await _departmentRepo.SaveAsync();

            return NoContent();
        }

        [HttpDelete("DeleteDepartment/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var department = await _departmentRepo.GetByIdAsync(id);
            if (department == null) return NotFound();

            _departmentRepo.Delete(department);
            await _departmentRepo.SaveAsync();

            return NoContent();
        }
    }
}
