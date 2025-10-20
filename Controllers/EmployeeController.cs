using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IGenericRepository<Employee> _employeeRepo;
        private readonly IWebHostEnvironment _env;      


        public EmployeeController(IGenericRepository<Employee> employeeRepo, IWebHostEnvironment env)
        {
            _employeeRepo = employeeRepo;
            _env = env;
        }

        [HttpGet("GetEmployees")]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _employeeRepo.GetAll()
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .ToListAsync();
            return Ok(employees);
        }

        [HttpGet("GetEmployeeById/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var employee = await _employeeRepo.GetByIdAsync(id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }

        [HttpPost("InsertEmployee")]
        public async Task<IActionResult> Create([FromForm] Employee employee)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (employee.EmployeeImage != null)
            {
                string webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                string uploadsFolder = Path.Combine(webRoot, "Images", "Employees");
                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(employee.EmployeeImage.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await employee.EmployeeImage.CopyToAsync(fileStream);
                }

                employee.ImagePath = "/Images/Employees/" + uniqueFileName;
            }

            bool isDuplicate = await _employeeRepo.IsDuplicateAsync(
                e => e.EmployeePhone == employee.EmployeePhone);

            if (isDuplicate)
            {
                return Conflict("Employee with this number already exists.");
            }

            await _employeeRepo.AddAsync(employee);
            await _employeeRepo.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = employee.EmployeeId }, employee);
        }


        [HttpPut("UpdateEmployee/{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] Employee employee)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _employeeRepo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            // Only check for duplicates if the name is actually changing
            if (existing.EmployeePhone != employee.EmployeePhone)
            {
                bool isDuplicate = await _employeeRepo.IsDuplicateAsync(
                    e => e.EmployeePhone == employee.EmployeePhone,
                    id);

                if (isDuplicate)
                {
                    return Conflict("Another employee with this number already exists.");
                }
            }

            existing.EmployeeName = employee.EmployeeName;
            existing.Designation = employee.Designation;
            existing.DepartmentId = employee.DepartmentId;
            existing.EmployeeEmail = employee.EmployeeEmail;
            existing.EmployeePhone = employee.EmployeePhone;
            existing.Remarks = employee.Remarks;

            // Handle image update
            if (employee.EmployeeImage != null)
            {
                string webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                string uploadsFolder = Path.Combine(webRoot, "Images", "Employees");
                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(employee.EmployeeImage.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await employee.EmployeeImage.CopyToAsync(fileStream);
                }

                // Optionally delete old image file here
                if (!string.IsNullOrEmpty(existing.ImagePath))
                {
                    string oldFilePath = Path.Combine(_env.WebRootPath, existing.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                        System.IO.File.Delete(oldFilePath);
                }

                existing.ImagePath = "/Images/Employees/" + uniqueFileName;
            }

            _employeeRepo.Update(existing);
            await _employeeRepo.SaveAsync();

            return NoContent();
        }

        [HttpDelete("DeleteEmployee/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _employeeRepo.GetByIdAsync(id);
            if (employee == null) return NotFound();

            // Optionally delete image file
            if (!string.IsNullOrEmpty(employee.ImagePath))
            {
                string imagePath = Path.Combine(_env.WebRootPath, employee.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                    System.IO.File.Delete(imagePath);
            }

            _employeeRepo.Delete(employee);
            await _employeeRepo.SaveAsync();

            return NoContent();
        }

        //Image
        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var dbPath = $"uploads/{uniqueFileName}"; // DB তে এটা Save করো
            return Ok(new { path = dbPath });
        }
    }
}


