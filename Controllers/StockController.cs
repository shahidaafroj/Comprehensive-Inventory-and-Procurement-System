using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly IGenericRepository<Stock> _stockRepository;

        public StockController(IGenericRepository<Stock> stockRepository)
        {
            _stockRepository = stockRepository;
        }

        // GET: api/Stock
        [HttpGet("GetStocks")]
        public async Task<ActionResult> GetAll()
        {
            var stocks = await _stockRepository.GetAll()
                .Include(s => s.Unit)
                .Include(s => s.Item)
                .Include(s => s.Warehouse)
                .Include(s => s.LocationComponent)
                .ToListAsync();

            return Ok(stocks);
        }

        // GET: api/Stock/5
        [HttpGet("GetStockById/{id}")]
        public async Task<ActionResult<Stock>> GetStockById(int id)
        {
            var stock = await _stockRepository.GetByIdAsync(id);
            if (stock == null)
                return NotFound();

            return Ok(stock);
        }

        // POST: api/Stock
        [HttpPost("InsertStock")]
        public async Task<ActionResult<Stock>> CreateStock([FromBody] Stock stock)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _stockRepository.AddAsync(stock);
            await _stockRepository.SaveAsync();

            return CreatedAtAction(nameof(GetStockById), new { id = stock.StockId }, stock);
        }

        // PUT: api/Stock/5
        [HttpPut("UpdateStock/{id}")]
        public async Task<IActionResult> UpdateStock(int id, [FromBody] Stock stock)
        {
            if (id != stock.StockId)
                return BadRequest("Stock ID mismatch");

            var existingStock = await _stockRepository.GetByIdAsync(id);
            if (existingStock == null)
                return NotFound();

            // Manual update for each property
            existingStock.ItemId = stock.ItemId;
            existingStock.UnitId = stock.UnitId;
            existingStock.Quantity = stock.Quantity;
            existingStock.WarehouseId = stock.WarehouseId;
            existingStock.LocationComponentId = stock.LocationComponentId;

            try
            {
                await _stockRepository.SaveAsync();
            }
            catch (Exception ex)
            {
                // Log error here
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

            return NoContent();
        }


        // DELETE: api/Stock/5
        [HttpDelete("DeleteStock/{id}")]
        public async Task<IActionResult> DeleteStock(int id)
        {
            var stock = await _stockRepository.GetByIdAsync(id);
            if (stock == null)
                return NotFound();

            _stockRepository.Delete(stock);
            await _stockRepository.SaveAsync();

            return NoContent();
        }
    }
}
