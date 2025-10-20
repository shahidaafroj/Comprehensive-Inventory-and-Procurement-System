using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private readonly IGenericRepository<Brand> _brandRepository;

        public BrandController(IGenericRepository<Brand> brandRepository)
        {
            _brandRepository = brandRepository;
        }

        // GET: api/brands
        [HttpGet("GetBrands")]
        public async Task<IActionResult> GetAll()
        {
            var brands = await _brandRepository.GetAllAsync();
            return Ok(brands);
        }

        // GET: api/brands/5
        [HttpGet("GetBrandById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var brand = await _brandRepository.GetByIdAsync(id);
            if (brand == null)
                return NotFound();

            return Ok(brand);
        }

        // POST: api/brands
        [HttpPost("InsertBrand")]
        public async Task<IActionResult> Create([FromBody] Brand brand)
        {
            if (brand == null)
                return BadRequest();

            bool isDuplicate = await _brandRepository.IsDuplicateAsync(
                b => b.BrandName == brand.BrandName);

            if (isDuplicate)
            {
                return Conflict("Brand with this name already exists.");
            }

            await _brandRepository.AddAsync(brand);
            await _brandRepository.SaveAsync();

            return CreatedAtAction(nameof(GetById), new { id = brand.BrandId }, brand);
        }

        // PUT: api/brands/5
        [HttpPut("UpdateBrand/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Brand brand)
        {
            if (brand == null || id != brand.BrandId)
                return BadRequest();

            var existing = await _brandRepository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();


            // Only check for duplicates if the name is actually changing
            if (existing.BrandName != brand.BrandName)
            {
                bool isDuplicate = await _brandRepository.IsDuplicateAsync(
                    b => b.BrandName == brand.BrandName,
                    id);

                if (isDuplicate)
                {
                    return Conflict("Another brand with this name already exists.");
                }
            }

            existing.BrandName = brand.BrandName;

            _brandRepository.Update(existing);
            await _brandRepository.SaveAsync();

            return NoContent();
        }

        // DELETE: api/brands/5
        [HttpDelete("DeleteBrand/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var brand = await _brandRepository.GetByIdAsync(id);
            if (brand == null)
                return NotFound();

            _brandRepository.Delete(brand);
            await _brandRepository.SaveAsync();

            return NoContent();
        }
    }
}
