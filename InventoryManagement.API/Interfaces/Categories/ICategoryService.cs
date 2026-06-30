using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Categories;

namespace InventoryManagement.API.Interfaces.Categories
{
    public interface ICategoryService
    {
        Task<Result<CategoryReadDTO>> CreateAsync(CategoryCreateDTO dto); //Abstract method for Creating a category        

        Task<Result<List<CategoryReadDTO>>> GetCategoriesAsync(); //Abstract method for Reading all Categories

        Task<Result<CategoryReadDTO?>> GetCategoryByIdAsync(int id); //Abstract method for Reading a Category by it's Id

        Task<Result<CategoryReadDTO?>> UpdateCategoryAsync(int id, CategoryUpdateDTO dto); //Abstract method for Updating a Category

        Task<Result<bool>> DeleteCategoryAsync(int id); //Abstract method for Deleting a Category
    }
}
