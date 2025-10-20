using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    //[Authorize]
    public class AisleController : ControllerBase
    {
        private readonly IGenericRepository<Aisle> _repository;

        public AisleController(IGenericRepository<Aisle> repository)
        {
            _repository = repository;
        }

        [HttpGet("GetAisles")]
        public async Task<ActionResult<IEnumerable<Aisle>>> GetAll()
        {
            var aisles = await _repository.GetAll()
                .Include(a => a.Warehouse)
                .ToListAsync();

            return Ok(aisles);
        }

        [HttpGet("GetAisleById/{id}")]
        public async Task<ActionResult<Aisle>> Get(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpGet("warehouse/{warehouseId}")]
        public async Task<ActionResult<IEnumerable<Aisle>>> GetByWarehouse(int warehouseId)
        {
            var items = await _repository.FindAsync(x => x.WarehouseId == warehouseId);
            return Ok(items);
        }

        [HttpPost("InsertAisle")]
        public async Task<ActionResult> Post([FromBody] Aisle aisle)
        {
            await _repository.AddAsync(aisle);
            await _repository.SaveAsync();
            return CreatedAtAction(nameof(Get), new { id = aisle.AisleId }, aisle);
        }

        [HttpPut("UpdateAisle/{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Aisle aisle)
        {
            if (id != aisle.AisleId) return BadRequest();
            _repository.Update(aisle);
            await _repository.SaveAsync();
            return NoContent();
        }

        [HttpDelete("DeleteAisle/{id}")]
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
