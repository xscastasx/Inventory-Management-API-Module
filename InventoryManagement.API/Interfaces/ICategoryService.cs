using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Categories;

namespace InventoryManagement.API.Interfaces
{
    public interface ICategoryService
    {
        Task<Category?> CreateAsync(string name);

        Task<List<CategoryReadDTO>> GetCategoriesAsync();

        Task<CategoryReadDTO?> GetCategoryByIdAsync(int id);

        Task<Category?> UpdateCategoryAsync(int id, CategoryUpdateDTO dto);

        Task<bool> DeleteCategoryAsync(int id);
    }
}
