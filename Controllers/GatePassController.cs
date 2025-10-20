using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GatePassController : ControllerBase
    {
        private readonly IGenericRepository<GatePass> _gatePassRepo;
        private readonly IGenericRepository<GatePassItem> _gatePassItemRepo;

        public GatePassController(
            IGenericRepository<GatePass> gatePassRepo,
            IGenericRepository<GatePassItem> gatePassItemRepo)
        {
            _gatePassRepo = gatePassRepo;
            _gatePassItemRepo = gatePassItemRepo;
        }

        // GET: api/GatePasses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GatePass>>> GetGatePasses()
        {
            var gatePasses = await _gatePassRepo.GetAllAsync();
            return Ok(gatePasses);
        }

        // GET: api/GatePasses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GatePass>> GetGatePass(int id)
        {
            var gatePass = await _gatePassRepo.GetByIdAsync(id);
            if (gatePass == null)
            {
                return NotFound();
            }
            return Ok(gatePass);
        }

        // POST: api/GatePasses
        [HttpPost]
        public async Task<ActionResult<GatePass>> PostGatePass(GatePass gatePass)
        {
            // Auto-generate GatePassNumber if needed (e.g., GP-YYYYMMDD-001)
            gatePass.GatePassNumber = GenerateGatePassNumber();

            await _gatePassRepo.AddAsync(gatePass);
            await _gatePassRepo.SaveAsync();

            // Add GatePassItems
            if (gatePass.GatePassItems != null)
            {
                foreach (var item in gatePass.GatePassItems)
                {
                    item.GatePassId = gatePass.GatePassId;
                    await _gatePassItemRepo.AddAsync(item);
                }
                await _gatePassItemRepo.SaveAsync();
            }

            return CreatedAtAction("GetGatePass", new { id = gatePass.GatePassId }, gatePass);
        }
        private string GenerateGatePassNumber()
        {
            // Get current date in YYYYMMDD format
            string datePart = DateTime.Now.ToString("yyyyMMdd");

            // Find the highest existing number for today
            var todayPasses = _gatePassRepo.FindAsync(gp => gp.GatePassNumber.StartsWith($"GP-{datePart}")).Result;

            // Determine the next sequence number
            int nextNumber = 1;
            if (todayPasses.Any())
            {
                var maxNumber = todayPasses
                    .Select(gp => int.Parse(gp.GatePassNumber.Split('-').Last()))
                    .Max();
                nextNumber = maxNumber + 1;
            }

            // Format with leading zeros
            return $"GP-{datePart}-{nextNumber:D3}";
        }
        // PUT: api/GatePasses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutGatePass(int id, GatePass gatePass)
        {
            if (id != gatePass.GatePassId)
            {
                return BadRequest();
            }

            _gatePassRepo.Update(gatePass);

            try
            {
                await _gatePassRepo.SaveAsync();
            }
            catch
            {
                if (!await GatePassExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/GatePasses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGatePass(int id)
        {
            var gatePass = await _gatePassRepo.GetByIdAsync(id);
            if (gatePass == null)
            {
                return NotFound();
            }

            _gatePassRepo.Delete(gatePass);
            await _gatePassRepo.SaveAsync();

            return NoContent();
        }

        private async Task<bool> GatePassExists(int id)
        {
            var gatePass = await _gatePassRepo.GetByIdAsync(id);
            return gatePass != null;
        }
    }
}
