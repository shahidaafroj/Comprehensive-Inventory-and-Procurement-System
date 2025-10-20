using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolePermissionController : ControllerBase
    {
        private readonly IGenericRepository<RolePermission> _repository;

        public RolePermissionController(IGenericRepository<RolePermission> repository)
        {
            _repository = repository;

        }

        // GET: api/RolePermissions
        [HttpGet("GetRolePermissions")]
        public async Task<ActionResult<IEnumerable<RolePermission>>> GetRolePermissions()
        {
            var rolePermissions = await _repository.GetAllAsync();
            return Ok(rolePermissions);
        }

        // GET: api/RolePermissions/5
        [HttpGet("GetRolePermission/{id}")]
        public async Task<ActionResult<RolePermission>> GetRolePermission(int id)
        {
            var rolePermission = await _repository.GetByIdAsync(id);

            if (rolePermission == null)
            {
                return NotFound();
            }

            return Ok(rolePermission);
        }


        [HttpPut, Route("UpdateRolePermission/{id}")]
        public async Task<IActionResult> UpdateRolePermission(int id, RolePermission rolePermission)
        {
            if (id != rolePermission.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _repository.UpdateAsync(rolePermission);
            }
            catch
            {
                if (!await _repository.ExistsAsync(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/RolePermissions
        [HttpPost("InsertRolePermission")]
        public async Task<ActionResult<RolePermission>> PostRolePermission(RolePermission rolePermission)
        {
            await _repository.AddAsync(rolePermission);

            return CreatedAtAction("GetRolePermission", new { id = rolePermission.Id }, rolePermission);
        }

        [HttpDelete("DeleteRolePermission/{id}")]
        public async Task<IActionResult> DeleteRolePermission(int id)
        {
            var day = await _repository.GetByIdAsync(id);
            if (day == null)
                return NotFound();

            await _repository.DeleteAsync(day);
            return NoContent();
        }
    }
}
