using InventoryManagement.API.Data;
using InventoryManagement.API.Domain;
using InventoryManagement.API.Models.DTOs.Categories;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace InventoryManagement.API.Services
{
    public class CategoryService
    {
        private readonly AppDbContext _db;
        private readonly ServiceHelpers _helpers;

        public CategoryService(AppDbContext db, ServiceHelpers helpers)
        {
            _db = db;
            _helpers = helpers;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _db.Categories.ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _db.Categories.FindAsync(id);
        }

        public async Task<Category?> CreateAsync(string name)
        {
            if (await CategoryNameExistsAsync(name)) 
                return null;

            var category = new Category { Name = name };

            _db.Categories.Add(category);
            await _db.SaveChangesAsync();

            return category;
        }

        public async Task<Category?> UpdateCategoryAsync(int id, CategoryUpdateDTO dto)
        {
            var updatedCategory = await _db.Categories.FindAsync(id);
            if (updatedCategory is null)
            {
                return null;
            }

            if (dto.Name is not null)
            {
                if (await CategoryNameExistsAsync(dto.Name))
                    return null;

                updatedCategory.Name = dto.Name;
            }


            await _db.SaveChangesAsync();

            return updatedCategory;

        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _db.Categories.FindAsync(id);
                if (category is null)
            {
                return false;
            }

                _db.Categories.Remove(category);
            await _db.SaveChangesAsync();

            return true;
        }
        private async Task<bool> CategoryNameExistsAsync(string name)
        {
            return await _db.Categories.AnyAsync(c => c.Name == name);
        }
    }
}
