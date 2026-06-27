using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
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
            if (await CategoryNameExistsAsync(dto.Name))
                return ApiResponse<CategoryReadDTO>.Fail("A category with that name already exists.");

            var category = _factory.Create(dto);

            _db.Categories.Add(category);
            await _db.SaveChangesAsync();

            var dtoRead = CategoryMapper.ToReadDTO(category);

            return ApiResponse<CategoryReadDTO>.Ok(dtoRead);
        }

        public async Task<ApiResponse<List<CategoryReadDTO>>> GetCategoriesAsync()
        {
            var results = await _db.Categories.ToListAsync();

            if (results.Count == 0)
                return ApiResponse<List<CategoryReadDTO>>.Fail("No categories found.");

            var dtoList = results.Select(CategoryMapper.ToReadDTO).ToList();

            return ApiResponse<List<CategoryReadDTO>>.Ok(dtoList);
        }

        public async Task<ApiResponse<CategoryReadDTO?>> GetCategoryByIdAsync(int id)
        {
            var result = await _db.Categories.FindAsync(id);

            if (result == null) 
                return ApiResponse<CategoryReadDTO>.Fail("Category not found");

            var dtoRead = CategoryMapper.ToReadDTO(result);

            return ApiResponse<CategoryReadDTO>.Ok(dtoRead);
        }

        public async Task<ApiResponse<CategoryReadDTO?>> UpdateCategoryAsync(int id, CategoryUpdateDTO dto) //DTO to Entity
        {
            var updatedCategory = await _db.Categories.FindAsync(id);

            if (updatedCategory is null)
            {
                return ApiResponse<CategoryReadDTO>.Fail("Category not found."); //Here
            }

            if (dto.Name is not null)
            {
                if (await CategoryNameExistsAsync(dto.Name))
                    return ApiResponse<CategoryReadDTO>.Fail("A category with that name already exists.");

                if (dto.Name is not null)
                {
                    if (await _db.Categories.AnyAsync(c => c.Name == dto.Name && c.Id != id))
                        return ApiResponse<CategoryReadDTO>.Fail("A category with that name already exists.");

                    updatedCategory.Name = dto.Name;
                }
            }

            await _db.SaveChangesAsync();

            var dtoRead = CategoryMapper.ToReadDTO(updatedCategory);

            return ApiResponse<CategoryReadDTO>.Ok(dtoRead);

        }

        public async Task<ApiResponse<bool>> DeleteCategoryAsync(int id)
        {
            var category = await _db.Categories.FindAsync(id);

            if (category == null)
                return ApiResponse<bool>.Fail("Category not found.");

            if (!await _rules.CanDeleteAsync(id))
                return ApiResponse<bool>.Fail("Category cannot be deleted because it has product types.");

            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true);
        }


        private async Task<bool> CategoryNameExistsAsync(string name)
        {
            return await _db.Categories.AnyAsync(c => c.Name == name);
        }
    }
}
