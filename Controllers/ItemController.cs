using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private readonly IItemRepository _itemRepository;

        public ItemController(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        // GET: api/ItemApi
        [HttpGet("GetItems")]
        public async Task<IActionResult> GetAll()
        {
            var items = await _itemRepository.GetAll()
                .Include(i => i.Category)
                .Include(i => i.SubCategory)
                .Include(i => i.Brand)
                .Include(i => i.Unit)
                .Include(i => i.PackSize)
                .ToListAsync();

            return Ok(items);
        }

        // GET: api/ItemApi/5
        [HttpGet("GetItemById/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _itemRepository.GetFullItemByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // POST: api/ItemApi
        [HttpPost("InsertItem")]
        public async Task<IActionResult> Post([FromBody] Item item)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var lastItem = await _itemRepository.GetLastItemAsync();
            int nextCode = 101;

            if (lastItem != null &&
                !string.IsNullOrEmpty(lastItem.ItemCode) &&
                lastItem.ItemCode.StartsWith("Item-") &&
                int.TryParse(lastItem.ItemCode.Replace("Item-", ""), out int lastCode))
            {
                nextCode = lastCode + 1;
            }

            item.ItemCode = $"Item-{nextCode}";

            // Fetch related entities from DB to generate ItemName
            var brand = await _itemRepository.GetBrandByIdAsync(item.BrandId);
            var subCategory = await _itemRepository.GetSubCategoryByIdAsync(item.SubCategoryId);
            var packSize = await _itemRepository.GetPackSizeByIdAsync(item.PackSizeId);

            item.ItemName = $"{brand?.BrandName} {subCategory?.SubCategoryName} {packSize?.Size}";

            await _itemRepository.AddAsync(item);
            return CreatedAtAction(nameof(Get), new { id = item.ItemId }, item);
        }

        // PUT: api/ItemApi/5
        [HttpPut("UpdateItem/{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Item updatedItem)
        {
            if (id != updatedItem.ItemId) return BadRequest("Item ID mismatch.");

            var existingItem = await _itemRepository.GetByIdAsync(id);
            if (existingItem == null) return NotFound();

            existingItem.ItemName = updatedItem.ItemName;
            existingItem.CategoryId = updatedItem.CategoryId;
            existingItem.SubCategoryId = updatedItem.SubCategoryId;
            existingItem.BrandId = updatedItem.BrandId;
            existingItem.UnitId = updatedItem.UnitId;
            existingItem.PackSizeId = updatedItem.PackSizeId;

            await _itemRepository.UpdateAsync(existingItem);
            return NoContent();
        }

        // DELETE: api/ItemApi/5
        [HttpDelete("DeleteItem/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingItem = await _itemRepository.GetByIdAsync(id);
            if (existingItem == null) return NotFound();

            await _itemRepository.DeleteAsync(id);
            return NoContent();
        }

        // GET: api/ItemApi/subcategories/3
        [HttpGet("GetSubCategoriesByCategory/{categoryId}")]
        public async Task<IActionResult> GetSubCategories(int categoryId)
        {
            var subCategories = await _itemRepository.GetSubCategoriesByCategoryIdAsync(categoryId);
            return Ok(subCategories);
        }

        //GetNextItemCode
        [HttpGet("GetNextItemCode")]
        public async Task<IActionResult> GetNextItemCode()
        {
            var lastItem = await _itemRepository.GetLastItemAsync();
            int nextCode = 101;

            if (lastItem != null &&
                !string.IsNullOrEmpty(lastItem.ItemCode) &&
                lastItem.ItemCode.StartsWith("Item-") &&
                int.TryParse(lastItem.ItemCode.Replace("Item-", ""), out int lastCode))
            {
                nextCode = lastCode + 1;
            }

            return Ok($"Item-{nextCode}");
        }
    }
}



//{
//    "categoryId": 1,
//  "subCategoryId": 2,
//  "brandId": 2,
//  "unitId": 1,
//  "packSizeId": 2
//}