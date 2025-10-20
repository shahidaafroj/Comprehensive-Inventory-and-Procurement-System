using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitSetController : ControllerBase
    {
        private readonly IGenericRepository<UnitSet> _unitSetRepo;

        public UnitSetController(IGenericRepository<UnitSet> unitSetRepo)
        {
            _unitSetRepo = unitSetRepo;
        }

        // GET: api/UnitSet
        [HttpGet("GetUnitSets")]
        public async Task<IActionResult> GetAll()
        {
            var unitSets = await _unitSetRepo.GetAllAsync();
            return Ok(unitSets);
        }

        // GET: api/UnitSet/5
        [HttpGet("GetUnitSetById/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var unitSet = await _unitSetRepo.GetByIdAsync(id);
            if (unitSet == null)
                return NotFound();

            return Ok(unitSet);
        }

        // POST: api/UnitSet
        [HttpPost("InsertUnitSet")]
        public async Task<IActionResult> Create([FromBody] UnitSet unitSet)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool isDuplicate = await _unitSetRepo.IsDuplicateAsync(
                us => us.NameOfUnitSet == unitSet.NameOfUnitSet);

            if (isDuplicate)
            {
                return Conflict("Unit Set with this name already exists.");
            }

            await _unitSetRepo.AddAsync(unitSet);
            await _unitSetRepo.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = unitSet.UnitSetId }, unitSet);
        }

        // PUT: api/UnitSet/5
        [HttpPut("UpdateUnitSet/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UnitSet unitSet)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _unitSetRepo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            // Only check for duplicates if the name is actually changing
            if (existing.NameOfUnitSet != unitSet.NameOfUnitSet)
            {
                bool isDuplicate = await _unitSetRepo.IsDuplicateAsync(
                    us => us.NameOfUnitSet == unitSet.NameOfUnitSet,
                    id);

                if (isDuplicate)
                {
                    return Conflict("Another unit set with this name already exists.");
                }
            }

            existing.NameOfUnitSet = unitSet.NameOfUnitSet;
            existing.Description = unitSet.Description;
            existing.Remarks = unitSet.Remarks;

            _unitSetRepo.Update(existing);
            await _unitSetRepo.SaveAsync();

            return NoContent();
        }

        // DELETE: api/UnitSet/5
        [HttpDelete("DeleteUnitSet/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var unitSet = await _unitSetRepo.GetByIdAsync(id);
            if (unitSet == null)
                return NotFound();

            _unitSetRepo.Delete(unitSet);
            await _unitSetRepo.SaveAsync();

            return NoContent();
        }
    }
}
