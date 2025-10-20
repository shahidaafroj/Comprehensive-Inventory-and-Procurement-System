using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RackController : ControllerBase
    {
        private readonly IGenericRepository<Rack> _repository;

        public RackController(IGenericRepository<Rack> repository)
        {
            _repository = repository;
        }

        [HttpGet("GetRacks")]
        public async Task<ActionResult<IEnumerable<Rack>>> GetAll()
        {
            var rackes = await _repository.GetAll()
                .Include(r => r.Warehouse)
                .ToListAsync();

           return Ok(rackes);
        }

        [HttpGet("GetRackById/{id}")]
        public async Task<ActionResult<Rack>> Get(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpGet("warehouse/{warehouseId}")]
        public async Task<ActionResult<IEnumerable<Rack>>> GetByWarehouse(int warehouseId) =>
            Ok(await _repository.FindAsync(x => x.WarehouseId == warehouseId));

        [HttpPost("InsertRack")]
        public async Task<ActionResult> Post([FromBody] Rack rack)
        {
            await _repository.AddAsync(rack);
            await _repository.SaveAsync();
            return CreatedAtAction(nameof(Get), new { id = rack.RackId }, rack);
        }

        [HttpPut("UpdateRack/{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Rack rack)
        {
            if (id != rack.RackId) return BadRequest();
            _repository.Update(rack);
            await _repository.SaveAsync();
            return NoContent();
        }

        [HttpDelete("DeleteRack/{id}")]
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
