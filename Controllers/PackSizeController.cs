using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PackSizesController : ControllerBase
    {
        private readonly IGenericRepository<PackSize> _packSizeRepository;

        public PackSizesController(IGenericRepository<PackSize> packSizeRepository)
        {
            _packSizeRepository = packSizeRepository;
        }

        // GET: api/packSizes
        [HttpGet("GetPackSizes")]
        public async Task<IActionResult> GetAll()
        {
            var packSizes = await _packSizeRepository.GetAllAsync();
            return Ok(packSizes);
        }

        // GET: api/packSizes/5
        [HttpGet("GetPackSizeById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var packSize = await _packSizeRepository.GetByIdAsync(id);
            if (packSize == null)
                return NotFound();

            return Ok(packSize);
        }

        // POST: api/packSizes
        [HttpPost("InsertPackSize")]
        public async Task<IActionResult> Create([FromBody] PackSize packSize)
        {
            if (packSize == null)
                return BadRequest();

            bool isDuplicate = await _packSizeRepository.IsDuplicateAsync(
                    p => p.Size == packSize.Size);

            if (isDuplicate)
            {
                return Conflict("Pack size with this name already exists.");
            }

            await _packSizeRepository.AddAsync(packSize);
            await _packSizeRepository.SaveAsync();

            return CreatedAtAction(nameof(GetById), new { id = packSize.PackSizeId }, packSize);
        }

        // PUT: api/packSizes/5
        [HttpPut("UpdatePackSize/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PackSize packSize)
        {
            if (packSize == null || id != packSize.PackSizeId)
                return BadRequest();

            var existing = await _packSizeRepository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            // Only check for duplicates if the name is actually changing
            if (existing.Size != packSize.Size)
            {
                bool isDuplicate = await _packSizeRepository.IsDuplicateAsync(
                    c => c.Size == packSize.Size,
                    id);

                if (isDuplicate)
                {
                    return Conflict("Another pack size with this name already exists.");
                }
            }

            existing.Size = packSize.Size;

            _packSizeRepository.Update(existing);
            await _packSizeRepository.SaveAsync();

            return NoContent();
        }

        // DELETE: api/packSizes/5
        [HttpDelete("DeletePackSize/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var packSize = await _packSizeRepository.GetByIdAsync(id);
            if (packSize == null)
                return NotFound();

            _packSizeRepository.Delete(packSize);
            await _packSizeRepository.SaveAsync();

            return NoContent();
        }
    }
}
