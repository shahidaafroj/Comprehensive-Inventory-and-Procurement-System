using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShelfController : ControllerBase
    {
        private readonly IGenericRepository<Shelf> _repository;

        public ShelfController(IGenericRepository<Shelf> repository)
        {
            _repository = repository;
        }

        [HttpGet("GetShelves")]
        public async Task<ActionResult<IEnumerable<Shelf>>> GetAll()
        {
            var shelves = await _repository.GetAll()
                .Include(s => s.Warehouse)
                .ToListAsync();

            return Ok(shelves);
        }

        [HttpGet("GetShelfById/{id}")]
        public async Task<ActionResult<Shelf>> Get(int id)
        {
            var shelf = await _repository.GetByIdAsync(id);
            if (shelf == null) return NotFound();
            return Ok(shelf);
        }

        [HttpGet("warehouse/{warehouseId}")]
        public async Task<ActionResult<IEnumerable<Shelf>>> GetByWarehouse(int warehouseId)
        {
            var shelves = await _repository.FindAsync(s => s.WarehouseId == warehouseId);
            return Ok(shelves);
        }

        [HttpPost("InsertShelf")]
        public async Task<ActionResult> Post([FromBody] Shelf shelf)
        {
            await _repository.AddAsync(shelf);
            await _repository.SaveAsync();
            return CreatedAtAction(nameof(Get), new { id = shelf.ShelfId }, shelf);
        }

        [HttpPut("UpdateShelf/{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Shelf shelf)
        {
            if (id != shelf.ShelfId) return BadRequest();
            _repository.Update(shelf);
            await _repository.SaveAsync();
            return NoContent();
        }

        [HttpDelete("DeleteShelf/{id}")]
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
