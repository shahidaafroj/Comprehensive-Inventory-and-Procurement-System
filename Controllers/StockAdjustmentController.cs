using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.DTOs;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockAdjustmentController : ControllerBase
    {
        private readonly IGenericRepository<StockAdjustment> _adjustRepo;
        private readonly IGenericRepository<Stock> _stockRepo;

        public StockAdjustmentController(
            IGenericRepository<StockAdjustment> adjustRepo,
            IGenericRepository<Stock> stockRepo)
        {
            _adjustRepo = adjustRepo;
            _stockRepo = stockRepo;
        }

        // GET: api/StockAdjustment
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rows = await _adjustRepo
                .GetAll()
                .Include(a => a.Stock).ThenInclude(s => s.Item)
                .Include(a => a.Stock.Unit)
                .ToListAsync();

            return Ok(rows);
        }

        // GET: api/StockAdjustment/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var row = await _adjustRepo.GetAll()
                .Include(a => a.Stock).ThenInclude(s => s.Item)
                .Include(a => a.Stock.Unit)
                .FirstOrDefaultAsync(a => a.StockAdjustmentId == id);

            return row is null ? NotFound() : Ok(row);
        }

        // POST: api/StockAdjustment
        [HttpPost]
        public async Task<IActionResult> Create(StockAdjustmentCreateDto dto)
        {
            var stock = await _stockRepo.GetByIdAsync(dto.StockId);
            if (stock is null)
                return BadRequest("Invalid StockId");

            if (dto.AdjustedQuantity <= 0)
                return BadRequest("AdjustedQuantity must be greater than zero");

            // Only create adjustment, don't update stock now
            var adjustment = new StockAdjustment
            {
                StockId = dto.StockId,
                AdjustedQuantity = dto.AdjustedQuantity,
                AdjustmentReason = dto.AdjustmentReason,
                AdjustmentType = dto.AdjustmentType,
                Requester = dto.Requester,
                AdjustmentDate = DateTime.Now,
                ApprovalStatus = ApprovalStatus.Pending
            };

            await _adjustRepo.AddAsync(adjustment);
            await _adjustRepo.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = adjustment.StockAdjustmentId }, adjustment);
        }

        // POST: api/StockAdjustment/{id}/approve
        [HttpPost("{id:int}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            var adj = await _adjustRepo.GetByIdAsync(id);
            if (adj is null) return NotFound();

            if (adj.ApprovalStatus != ApprovalStatus.Pending)
                return BadRequest("Already approved/rejected.");

            var stock = await _stockRepo.GetByIdAsync(adj.StockId);
            if (stock == null) return BadRequest("Stock not found.");

            if (adj.AdjustmentType == "Increase")
            {
                stock.Quantity += adj.AdjustedQuantity;
            }
            else if (adj.AdjustmentType == "Decrease")
            {
                if (stock.Quantity < adj.AdjustedQuantity)
                    return BadRequest("Insufficient stock to decrease.");

                stock.Quantity -= adj.AdjustedQuantity;
            }
            else
            {
                return BadRequest("Invalid AdjustmentType.");
            }

            adj.ApprovalStatus = ApprovalStatus.Approved;
            adj.ApprovedBy = User.Identity?.Name ?? "Store Manager";
            adj.ApprovalDate = DateTime.Now;

            _stockRepo.Update(stock);
            _adjustRepo.Update(adj);

            await _stockRepo.SaveAsync();
            await _adjustRepo.SaveAsync();

            return NoContent();
        }

        // POST: api/StockAdjustment/{id}/reject
        [HttpPost("{id:int}/reject")]
        public async Task<IActionResult> Reject(int id, [FromBody] string reason)
        {
            var adj = await _adjustRepo.GetByIdAsync(id);
            if (adj is null) return NotFound();

            if (adj.ApprovalStatus != ApprovalStatus.Pending)
                return BadRequest("Already approved/rejected.");

            adj.ApprovalStatus = ApprovalStatus.Rejected;
            adj.ApprovedBy = User.Identity?.Name ?? "Store Manager";
            adj.ApprovalDate = DateTime.Now;
            adj.AdjustmentReason += $" | Rejected: {reason}";

            _adjustRepo.Update(adj);
            await _adjustRepo.SaveAsync();

            return NoContent();
        }

        // PUT: api/StockAdjustment/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, StockAdjustmentUpdateDto dto)
        {
            var adj = await _adjustRepo.GetByIdAsync(id);
            if (adj is null) return NotFound();

            if (adj.ApprovalStatus != ApprovalStatus.Pending)
                return BadRequest("Only pending adjustments can be updated.");

            adj.AdjustedQuantity = dto.AdjustedQuantity;
            adj.AdjustmentReason = dto.AdjustmentReason;
            adj.AdjustmentType = dto.AdjustmentType;

            _adjustRepo.Update(adj);
            await _adjustRepo.SaveAsync();

            return NoContent();
        }

        // DELETE: api/StockAdjustment/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var adj = await _adjustRepo.GetByIdAsync(id);
            if (adj is null) return NotFound();

            if (adj.ApprovalStatus == ApprovalStatus.Approved)
                return BadRequest("Cannot delete approved adjustment.");

            _adjustRepo.Delete(adj);
            await _adjustRepo.SaveAsync();

            return NoContent();
        }
    }
}
