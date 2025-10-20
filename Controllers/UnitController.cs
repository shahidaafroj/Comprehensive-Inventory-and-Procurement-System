using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitController : ControllerBase
    {
        private readonly IGenericRepository<Unit> _unitRepo;

        public UnitController(IGenericRepository<Unit> unitRepo)
        {
            _unitRepo = unitRepo;
        }

        // GET: api/Unit
        [HttpGet("GetUnits")]
        public async Task<IActionResult> GetAll()
        {
            var units = await _unitRepo.GetAll()
                .Include(ut => ut.UnitSet)
                .ToListAsync(); 
            return Ok(units);
        }

        // GET: api/Unit/5
        [HttpGet("GetUnitById/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var unit = await _unitRepo.GetByIdAsync(id);
            if (unit == null)
                return NotFound();

            return Ok(unit);
        }

        // POST: api/Unit
        [HttpPost("InsertUnit")]
        public async Task<IActionResult> Create([FromBody] Unit unit)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool isDuplicate = await _unitRepo.IsDuplicateAsync(
                u => u.NameOfUnit == unit.NameOfUnit);

            if (isDuplicate)
            {
                return Conflict("Unit name with this name already exists.");
            }

            // Check for existing base unit in the same UnitSet
            if (unit.IsBaseUnit)
            {
                var existingBaseUnit = await _unitRepo.GetAll()
                    .FirstOrDefaultAsync(u => u.UnitSetId == unit.UnitSetId && u.IsBaseUnit);

                if (existingBaseUnit != null)
                {
                    return BadRequest("This UnitSet already has a base unit. Only one base unit is allowed per UnitSet.");
                }
            }

            await _unitRepo.AddAsync(unit);
            await _unitRepo.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = unit.UnitId }, unit);
        }

        // PUT: api/Unit/5
        [HttpPut("UpdateUnit/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Unit unit)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _unitRepo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            // Only check for duplicates if the name is actually changing
            if (existing.NameOfUnit != unit.NameOfUnit)
            {
                bool isDuplicate = await _unitRepo.IsDuplicateAsync(
                    u => u.NameOfUnit == unit.NameOfUnit,
                    id);

                if (isDuplicate)
                {
                    return Conflict("Another unit name with this name already exists.");
                }
            }

            // Check for base unit conflict when changing to base unit
            if (unit.IsBaseUnit && !existing.IsBaseUnit)
            {
                var existingBaseUnit = await _unitRepo.GetAll()
                    .FirstOrDefaultAsync(u => u.UnitSetId == unit.UnitSetId && u.IsBaseUnit && u.UnitId != id);

                if (existingBaseUnit != null)
                {
                    return BadRequest("This UnitSet already has a base unit. Only one base unit is allowed per UnitSet.");
                }
            }

            existing.NameOfUnit = unit.NameOfUnit;
            existing.UnitSetId = unit.UnitSetId;
            existing.UnitFactor = unit.UnitFactor;
            existing.IsBaseUnit = unit.IsBaseUnit;
            existing.Description = unit.Description;
            existing.Remarks = unit.Remarks;

            _unitRepo.Update(existing);
            await _unitRepo.SaveAsync();

            return NoContent();
        }

        // DELETE: api/Unit/5
        [HttpDelete("DeleteUnit/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var unit = await _unitRepo.GetByIdAsync(id);
            if (unit == null)
                return NotFound();

            _unitRepo.Delete(unit);
            await _unitRepo.SaveAsync();

            return NoContent();
        }
    }
}
