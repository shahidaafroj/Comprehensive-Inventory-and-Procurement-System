using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Data;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitSetWithUnitController : ControllerBase
    {
        private readonly IGenericRepository<UnitSet> _unitSetRepo;
        private readonly ApplicationDbContext _context;

        public UnitSetWithUnitController(IGenericRepository<UnitSet> unitSetRepo, ApplicationDbContext context)
        {
            _unitSetRepo = unitSetRepo;
            _context = context;
        }

        // GET: api/UnitSetWithUnit
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var unitSets = await _context.UnitSets
                .Include(us => us.Units)
                .ToListAsync();

            return Ok(unitSets);
        }

        // GET: api/UnitSetWithUnit/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var unitSet = await _context.UnitSets
                .Include(us => us.Units)
                .FirstOrDefaultAsync(us => us.UnitSetId == id);

            if (unitSet == null)
                return NotFound();

            return Ok(unitSet);
        }

        // POST: api/UnitSetWithUnit
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UnitSet unitSet)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _context.UnitSets.AddAsync(unitSet);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = unitSet.UnitSetId }, unitSet);
        }

        // PUT: api/UnitSetWithUnit/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UnitSet unitSet)
        {
            if (id != unitSet.UnitSetId)
                return BadRequest("UnitSet ID mismatch.");

            var existingSet = await _context.UnitSets
                .Include(us => us.Units)
                .FirstOrDefaultAsync(us => us.UnitSetId == id);

            if (existingSet == null)
                return NotFound();

            // Update main entity
            existingSet.NameOfUnitSet = unitSet.NameOfUnitSet;
            existingSet.Description = unitSet.Description;
            existingSet.Remarks = unitSet.Remarks;

            // Remove existing units and add new ones
            _context.Units.RemoveRange(existingSet.Units);
            existingSet.Units = unitSet.Units;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/UnitSetWithUnit/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var unitSet = await _context.UnitSets
                .Include(us => us.Units)
                .FirstOrDefaultAsync(us => us.UnitSetId == id);

            if (unitSet == null)
                return NotFound();

            _context.Units.RemoveRange(unitSet.Units);
            _context.UnitSets.Remove(unitSet);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
