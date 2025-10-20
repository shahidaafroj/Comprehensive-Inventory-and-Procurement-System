using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BinsController : ControllerBase
    {
        private readonly IGenericRepository<Bin> _repository;

        public BinsController(IGenericRepository<Bin> repository)
        {
            _repository = repository;
        }

        [HttpGet("GetBins")]
        public async Task<ActionResult<IEnumerable<Bin>>> GetAll()
        {
            var bins = await _repository.GetAll()
                .Include(b => b.Warehouse)
                .ToListAsync();

            return Ok(bins);
        }

        [HttpGet("GetBinById/{id}")]
        public async Task<ActionResult<Bin>> Get(int id)
        {
            var bin = await _repository.GetByIdAsync(id);
            if (bin == null) return NotFound();
            return Ok(bin);
        }

        [HttpGet("warehouse/{warehouseId}")]
        public async Task<ActionResult<IEnumerable<Bin>>> GetByWarehouse(int warehouseId)
        {
            var bins = await _repository.FindAsync(b => b.WarehouseId == warehouseId);
            return Ok(bins);
        }

        [HttpPost("InsertBin")]
        public async Task<ActionResult> Post([FromBody] Bin bin)
        {
            await _repository.AddAsync(bin);
            await _repository.SaveAsync();
            return CreatedAtAction(nameof(Get), new { id = bin.BinId }, bin);
        }

        [HttpPut("UpdateBin/{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Bin bin)
        {
            if (id != bin.BinId) return BadRequest();
            _repository.Update(bin);
            await _repository.SaveAsync();
            return NoContent();
        }

        [HttpDelete("DeleteBin/{id}")]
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
