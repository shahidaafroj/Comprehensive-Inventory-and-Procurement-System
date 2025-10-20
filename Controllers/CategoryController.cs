using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IGenericRepository<Category> _categoryRepo;

        public CategoryController(IGenericRepository<Category> categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        // GET: api/Category
        [HttpGet("GetCategories")]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoryRepo.GetAllAsync();
            return Ok(categories);
        }

        // GET: api/Category/5
        [HttpGet("GetCategoryById/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
                return NotFound();

            return Ok(category);
        }

        // POST: api/Category
        [HttpPost("InsertCategory")]
        public async Task<IActionResult> Create([FromBody] Category category)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool isDuplicate = await _categoryRepo.IsDuplicateAsync(
                    c => c.CategoryName == category.CategoryName);

            if (isDuplicate)
            {
                return Conflict("Category with this name already exists.");
            }

            await _categoryRepo.AddAsync(category);
            await _categoryRepo.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = category.CategoryId }, category);
        }

        // PUT: api/Category/5
        [HttpPut("UpdateCategory/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Category category)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != category.CategoryId)
                return BadRequest("ID mismatch");

            var existing = await _categoryRepo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            // Only check for duplicates if the name is actually changing
            if (existing.CategoryName != category.CategoryName)
            {
                bool isDuplicate = await _categoryRepo.IsDuplicateAsync(
                    c => c.CategoryName == category.CategoryName,
                    id);

                if (isDuplicate)
                {
                    return Conflict("Another category with this name already exists.");
                }
            }

            // Update properties
            existing.CategoryName = category.CategoryName;

            try
            {
                _categoryRepo.Update(existing);
                await _categoryRepo.SaveAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _categoryRepo.ExistsAsync(id))
                    return NotFound();
                throw;
            }
        }

        // DELETE: api/Category/5
        [HttpDelete("DeleteCategory/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
                return NotFound();

            _categoryRepo.Delete(category);
            await _categoryRepo.SaveAsync();

            return NoContent();
        }
    }
}
