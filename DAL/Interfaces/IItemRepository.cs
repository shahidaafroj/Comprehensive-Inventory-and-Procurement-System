using FinalProject_R62_GA.Models;

namespace FinalProject_R62_GA.DAL.Interfaces
{
    public interface IItemRepository
    {
        Task<List<Item>> GetAllAsync();
        IQueryable<Item> GetAll();
        Task<Item?> GetByIdAsync(int id);
        Task<Item?> GetFullItemByIdAsync(int id);
        Task AddAsync(Item item);
        Task UpdateAsync(Item item);
        Task DeleteAsync(int id);
        Task<Item?> GetLastItemAsync();
        Task<List<SubCategory>> GetSubCategoriesByCategoryIdAsync(int categoryId);
        Task<Brand?> GetBrandByIdAsync(int id);
        Task<SubCategory?> GetSubCategoryByIdAsync(int id);
        Task<PackSize?> GetPackSizeByIdAsync(int id);
    }
}
