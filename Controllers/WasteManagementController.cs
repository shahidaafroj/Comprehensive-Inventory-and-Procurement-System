using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WasteManagementController : ControllerBase
    {
        private readonly IGenericRepository<WasteManagement> _wasteRepo;
        private readonly IGenericRepository<Stock> _stockRepo;

        public WasteManagementController(
            IGenericRepository<WasteManagement> wasteRepo,
            IGenericRepository<Stock> stockRepo)
        {
            _wasteRepo = wasteRepo;
            _stockRepo = stockRepo;
        }

        // GET: api/WasteManagement/GetWastes
        [HttpGet("GetWastes")]
        public async Task<ActionResult<IEnumerable<WasteManagement>>> GetAll()
        {
            var wastes = await _wasteRepo.GetAll()
                .Include(w => w.Stock)
                    .ThenInclude(s => s.Item)
                .Include(w => w.Stock.Unit)
                .ToListAsync();

            return Ok(wastes);
        }

        // GET: api/WasteManagement/GetWaste/5
        [HttpGet("GetWaste/{id}")]
        public async Task<ActionResult<WasteManagement>> Get(int id)
        {
            var waste = await _wasteRepo.GetByIdAsync(id);
            if (waste == null)
                return NotFound();

            return Ok(waste);
        }

        // POST: api/WasteManagement/InsertWaste
        [HttpPost("InsertWaste")]
        public async Task<IActionResult> Insert([FromBody] WasteManagement waste)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var stock = await _stockRepo.GetByIdAsync(waste.StockId);
            if (stock == null)
                return BadRequest("Invalid StockId");

            if (waste.DamagedQuantity <= 0)
                return BadRequest("Damaged quantity must be greater than zero");

            if (stock.Quantity < waste.DamagedQuantity)
                return BadRequest("Damaged quantity exceeds current stock");

            // Update stock quantity
            stock.Quantity -= waste.DamagedQuantity;
            _stockRepo.Update(stock);

            // Save waste record
            await _wasteRepo.AddAsync(waste);

            // Commit both changes
            await _stockRepo.SaveAsync(); // Save stock first
            await _wasteRepo.SaveAsync(); // Then save waste record

            return CreatedAtAction(nameof(Get), new { id = waste.WasteManagementId }, waste);
        }

        // PUT: api/WasteManagement/UpdateWaste/5
        [HttpPut("UpdateWaste/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] WasteManagement updatedWaste)
        {
            if (id != updatedWaste.WasteManagementId)
                return BadRequest("ID mismatch");

            var existingWaste = await _wasteRepo.GetByIdAsync(id);
            if (existingWaste == null)
                return NotFound();

            var stock = await _stockRepo.GetByIdAsync(existingWaste.StockId);
            if (stock == null)
                return BadRequest("Related stock not found");

            // Revert previous damaged quantity
            stock.Quantity += existingWaste.DamagedQuantity;

            // Check new damaged quantity
            if (stock.Quantity < updatedWaste.DamagedQuantity)
                return BadRequest("Not enough stock available for updated damaged quantity");

            // Subtract new damage quantity
            stock.Quantity -= updatedWaste.DamagedQuantity;
            _stockRepo.Update(stock);

            // Update waste entry
            existingWaste.StockId = updatedWaste.StockId;
            existingWaste.DamagedQuantity = updatedWaste.DamagedQuantity;
            existingWaste.Reason = updatedWaste.Reason;
            existingWaste.WasteDate = updatedWaste.WasteDate;
            existingWaste.HandledBy = updatedWaste.HandledBy;

            await _wasteRepo.SaveAsync();
            await _stockRepo.SaveAsync();

            return NoContent();
        }

        // DELETE: api/WasteManagement/DeleteWaste/5
        [HttpDelete("DeleteWaste/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var waste = await _wasteRepo.GetByIdAsync(id);
            if (waste == null)
                return NotFound();

            var stock = await _stockRepo.GetByIdAsync(waste.StockId);
            if (stock != null)
            {
                stock.Quantity += waste.DamagedQuantity;
                _stockRepo.Update(stock);
                await _stockRepo.SaveAsync();
            }

            _wasteRepo.Delete(waste);
            await _wasteRepo.SaveAsync();

            return NoContent();
        }
    }
}


//Post
//{
//    "stockId": 1,
//  "damagedQuantity": 5,
//  "reason": "Broken during transport",
//  "wasteDate": "2025-06-16T10:30:00",
//  "handledBy": "Jalal Uddin"
//}

//Put
//{
//  "WasteManagementId": 1,
//  "stockId": 1,
//  "damagedQuantity": 4,
//  "reason": "Broken during transport",
//  "wasteDate": "2025-06-16T10:30:00",
//  "handledBy": "Jalal Uddin"
//}
