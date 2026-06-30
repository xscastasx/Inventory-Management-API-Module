using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.Categories;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace InventoryManagement.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _db;
        private readonly ServiceHelpers _helpers;
        private readonly ICategoryFactory _factory;
        private readonly ICategoryRules _rules;

        public CategoryService(AppDbContext db, ServiceHelpers helpers, ICategoryFactory factory, ICategoryRules rules)
        {
            _db = db;
            _helpers = helpers;
            _factory = factory;
            _rules = rules;
        }
        public async Task<ApiResponse<CategoryReadDTO>> CreateAsync(CategoryCreateDTO dto)
        {
            if (await CategoryNameExistsAsync(dto.Name)) //Validates name duplicates
                return ApiResponse<CategoryReadDTO>.Fail("A category with that name already exists.");

            var category = _factory.Create(dto);

            _db.Categories.Add(category);
            await _db.SaveChangesAsync();

            var dtoRead = CategoryMapper.ToReadDTO(category); //Maps the category into a CategoryReadDTO

            return ApiResponse<CategoryReadDTO>.Ok(dtoRead); //Then CategoryReadDTO is sends as an ApiResponse object
        }

        public async Task<ApiResponse<List<CategoryReadDTO>>> GetCategoriesAsync()
        {
            var results = await _db.Categories.ToListAsync();

            if (results.Count == 0) //Validates absence of Categories
                return ApiResponse<List<CategoryReadDTO>>.Fail("No categories found.");

            var dtoList = results.Select(CategoryMapper.ToReadDTO).ToList(); //Maps the results into a List<CategoryReadDTO>

            return ApiResponse<List<CategoryReadDTO>>.Ok(dtoList); //Then returns it as an ApiResponse<List<CategoryReadDTO>>
        }

        public async Task<ApiResponse<CategoryReadDTO?>> GetCategoryByIdAsync(int id)
        {
            var result = await _db.Categories.FindAsync(id);

            if (result == null) //Validates Category by it's Id
                return ApiResponse<CategoryReadDTO?>.Fail("Category not found");

            var dtoRead = CategoryMapper.ToReadDTO(result);

            return ApiResponse<CategoryReadDTO?>.Ok(dtoRead);
        }

        public async Task<ApiResponse<CategoryReadDTO?>> UpdateCategoryAsync(int id, CategoryUpdateDTO dto)
        {
            var result = await _db.Categories.FindAsync(id);

            if (result is null)
            {
                return ApiResponse<CategoryReadDTO?>.Fail("Category not found.");
            }

            if (dto.Name is not null)
            {
                if (await CategoryNameExistsAsync(dto.Name)) //If the user tries to Update name to an existing name
                    return ApiResponse<CategoryReadDTO?>.Fail("A category with that name already exists.");

                    result.Name = dto.Name;
            }

            await _db.SaveChangesAsync();

            var dtoRead = CategoryMapper.ToReadDTO(result);

            return ApiResponse<CategoryReadDTO?>.Ok(dtoRead);

        }

        public async Task<ApiResponse<bool>> DeleteCategoryAsync(int id)
        {
            var result = await _db.Categories.FindAsync(id);

            if (result == null)
                return ApiResponse<bool>.Fail("Category not found.");

            if (!await _rules.CanDeleteAsync(id)) //Calls the rule to validate if the product can be deleted
                return ApiResponse<bool>.Fail("Category cannot be deleted because it has product types.");

            _db.Categories.Remove(result);
            await _db.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true);
        }


        private async Task<bool> CategoryNameExistsAsync(string name)
        {
            return await _db.Categories.AnyAsync(c => c.Name == name);
        }
    }
}
