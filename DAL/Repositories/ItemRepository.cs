using FinalProject_R62_GA.DAL.Interfaces;
using FinalProject_R62_GA.Data;
using FinalProject_R62_GA.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_R62_GA.DAL.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly ApplicationDbContext _context;

        public ItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Item>> GetAllAsync()
        {
            return await _context.Items
                .Include(i => i.Category)
                .Include(i => i.SubCategory)
                .Include(i => i.Brand)
                .Include(i => i.Unit)
                .Include(i => i.PackSize)
                .ToListAsync();
        }
        public IQueryable<Item> GetAll()
        {
            return _context.Items.AsQueryable();
        }
        public async Task<Item?> GetByIdAsync(int id)
        {
            return await _context.Items.FindAsync(id);
        }

        public async Task<Item?> GetFullItemByIdAsync(int id)
        {
            return await _context.Items
                .Include(i => i.Category)
                .Include(i => i.SubCategory)
                .Include(i => i.Brand)
                .Include(i => i.Unit)
                .Include(i => i.PackSize)
                .FirstOrDefaultAsync(i => i.ItemId == id);
        }

        public async Task<Item?> GetLastItemAsync()
        {
            return await _context.Items
                .OrderByDescending(i => i.ItemId)
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(Item item)
        {
            _context.Items.Add(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Item item)
        {
            _context.Items.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item != null)
            {
                _context.Items.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<SubCategory>> GetSubCategoriesByCategoryIdAsync(int categoryId)
        {
            return await _context.SubCategories
                .Where(sc => sc.CategoryId == categoryId)
                .ToListAsync();
        }
        public async Task<Brand?> GetBrandByIdAsync(int id)
        {
            return await _context.Brands.FirstOrDefaultAsync(b => b.BrandId == id);
        }
        public async Task<SubCategory?> GetSubCategoryByIdAsync(int id)
        {
            return await _context.SubCategories.FirstOrDefaultAsync(b => b.SubCategoryId == id);
        }
        public async Task<PackSize?> GetPackSizeByIdAsync(int id)
        {
            return await _context.PackSizes.FirstOrDefaultAsync(b => b.PackSizeId == id);
        }
    }
}
