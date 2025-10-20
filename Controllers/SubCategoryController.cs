using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubCategoryController : ControllerBase
    {
        private readonly IGenericRepository<SubCategory> _subCategoryRepo;

        public SubCategoryController(IGenericRepository<SubCategory> subCategoryRepo)
        {
            _subCategoryRepo = subCategoryRepo;
        }

        // GET: api/SubCategory
        [HttpGet("GetSubCategories")]
        public async Task<IActionResult> GetAll()
        {
            var subCategories = await _subCategoryRepo.GetAll()
                .Include(sc => sc.Category)
                .ToListAsync();

            return Ok(subCategories);
        }

        // GET: api/SubCategory/5
        [HttpGet("GetSubCategoryById/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var subCategory = await _subCategoryRepo.GetByIdAsync(id);
            if (subCategory == null)
                return NotFound();

            return Ok(subCategory);
        }

        // POST: api/SubCategory
        [HttpPost("InsertSubCategory")]
        public async Task<IActionResult> Create([FromBody] SubCategory subCategory)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool isDuplicate = await _subCategoryRepo.IsDuplicateAsync(
                sc => sc.SubCategoryName == subCategory.SubCategoryName);

            if (isDuplicate)
            {
                return Conflict("Sub Category with this name already exists.");
            }

            await _subCategoryRepo.AddAsync(subCategory);
            await _subCategoryRepo.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = subCategory.SubCategoryId }, subCategory);
        }

        // PUT: api/SubCategory/5
        [HttpPut("UpdateSubCategory/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SubCategory subCategory)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _subCategoryRepo.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            // Only check for duplicates if the name is actually changing
            if (existing.SubCategoryName != subCategory.SubCategoryName)
            {
                bool isDuplicate = await _subCategoryRepo.IsDuplicateAsync(
                    sc => sc.SubCategoryName == subCategory.SubCategoryName,
                    id);

                if (isDuplicate)
                {
                    return Conflict("Another sub category with this name already exists.");
                }
            }

            existing.SubCategoryName = subCategory.SubCategoryName;
            existing.CategoryId = subCategory.CategoryId;

            _subCategoryRepo.Update(existing);
            await _subCategoryRepo.SaveAsync();

            return NoContent();
        }

        // DELETE: api/SubCategory/5
        [HttpDelete("DeleteSubCategory/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var subCategory = await _subCategoryRepo.GetByIdAsync(id);
            if (subCategory == null)
                return NotFound();

            _subCategoryRepo.Delete(subCategory);
            await _subCategoryRepo.SaveAsync();

            return NoContent();
        }
    }
}
