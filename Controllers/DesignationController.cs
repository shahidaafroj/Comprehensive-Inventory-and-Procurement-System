using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationController : ControllerBase
    {
        private readonly IGenericRepository<Designation> _designationRepository;

        public DesignationController(IGenericRepository<Designation> designationRepository)
        {
            _designationRepository = designationRepository;
        }

        // GET: api/Designations
        [HttpGet("GetDesignations")]
        public async Task<ActionResult<IEnumerable<Designation>>> GetDesignations()
        {
            var designations = await _designationRepository.GetAllAsync();
            return Ok(designations);
        }

        // GET: api/Designations/5
        [HttpGet("GetDesignationById/{id}")]
        public async Task<ActionResult<Designation>> GetDesignation(int id)
        {
            var designation = await _designationRepository.GetByIdAsync(id);
            if (designation == null)
            {
                return NotFound();
            }
            return Ok(designation);
        }

        // POST: api/Designations
        [HttpPost("InsertDesignation")]
        public async Task<ActionResult<Designation>> CreateDesignation(Designation designation)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            bool isDuplicate = await _designationRepository.IsDuplicateAsync(
                d => d.DesignationName == designation.DesignationName);

            if (isDuplicate)
            {
                return Conflict("Designation with this name already exists.");
            }

            await _designationRepository.AddAsync(designation);
            await _designationRepository.SaveAsync();

            // Return the created entity with the route to GET it
            return CreatedAtAction(nameof(GetDesignation), new { id = designation.DesignationId }, designation);
        }

        // PUT: api/Designations/5
        [HttpPut("UpdateDesignation/{id}")]
        public async Task<IActionResult> UpdateDesignation(int id, Designation designation)
        {
            if (id != designation.DesignationId)
            {
                return BadRequest("Designation ID mismatch");
            }

            var existingDesignation = await _designationRepository.GetByIdAsync(id);
            if (existingDesignation == null)
            {
                return NotFound();
            }

            // Only check for duplicates if the name is actually changing
            if (existingDesignation.DesignationName != designation.DesignationName)
            {
                bool isDuplicate = await _designationRepository.IsDuplicateAsync(
                    c => c.DesignationName == designation.DesignationName,
                    id);

                if (isDuplicate)
                {
                    return Conflict("Another designation with this name already exists.");
                }
            }

            // Update properties
            existingDesignation.DesignationName = designation.DesignationName;
            existingDesignation.Remarks = designation.Remarks;

            _designationRepository.Update(existingDesignation);
            await _designationRepository.SaveAsync();

            return NoContent();
        }

        // DELETE: api/Designations/5
        [HttpDelete("DeleteDesignation/{id}")]
        public async Task<IActionResult> DeleteDesignation(int id)
        {
            var designation = await _designationRepository.GetByIdAsync(id);
            if (designation == null)
            {
                return NotFound();
            }

            _designationRepository.Delete(designation);
            await _designationRepository.SaveAsync();

            return NoContent();
        }
    }
}
