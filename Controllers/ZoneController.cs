using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZoneController : ControllerBase
    {
        private readonly IGenericRepository<Zone> _repository;

        public ZoneController(IGenericRepository<Zone> repository)
        {
            _repository = repository;
        }

        [HttpGet("GetZones")]
        public async Task<ActionResult<IEnumerable<Zone>>> GetAll()
        {
           var zones = await _repository.GetAll()
                .Include(z => z.Warehouse)
                .ToListAsync();

           return Ok(zones);
        }

        [HttpGet("GetZoneById/{id}")]
        public async Task<ActionResult<Zone>> Get(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpGet("warehouse/{warehouseId}")]
        public async Task<ActionResult<IEnumerable<Zone>>> GetByWarehouse(int warehouseId) =>
            Ok(await _repository.FindAsync(z => z.WarehouseId == warehouseId));

        [HttpPost("InsertZone")]
        public async Task<ActionResult> Post([FromBody] Zone zone)
        {
            await _repository.AddAsync(zone);
            await _repository.SaveAsync();
            return CreatedAtAction(nameof(Get), new { id = zone.ZoneId }, zone);
        }

        [HttpPut("UpdateZone/{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Zone zone)
        {
            if (id != zone.ZoneId) return BadRequest();
            _repository.Update(zone);
            await _repository.SaveAsync();
            return NoContent();
        }

        [HttpDelete("DeleteZone/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return NotFound();
            _repository.Delete(existing);
            await _repository.SaveAsync();
            return NoContent();
        }
    }
}
