using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Categories;

namespace InventoryManagement.API.Interfaces
{
    public interface ICategoryService
    {
        Task<ApiResponse<CategoryReadDTO>> CreateAsync(CategoryCreateDTO dto);

        Task<ApiResponse<List<CategoryReadDTO>>> GetCategoriesAsync();

        Task<ApiResponse<CategoryReadDTO?>> GetCategoryByIdAsync(int id);

        Task<ApiResponse<CategoryReadDTO?>> UpdateCategoryAsync(int id, CategoryUpdateDTO dto);

        Task<ApiResponse<bool>> DeleteCategoryAsync(int id);
    }
}
