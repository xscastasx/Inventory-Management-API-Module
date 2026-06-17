using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Models.Domain;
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
                return null; //Here

            var category = new Category { Name = name };

            _db.Categories.Add(category);
            await _db.SaveChangesAsync();

            return category;
        }

        public async Task<Category?> UpdateCategoryAsync(int id, CategoryUpdateDTO dto) //DTO to Entity
        {
            var updatedCategory = await _db.Categories.FindAsync(id);
            if (updatedCategory is null)
            {
                return null; //Here
            }

            if (dto.Name is not null)
            {
                if (await CategoryNameExistsAsync(dto.Name))
                    return null; //Here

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
                return false; //Here False
            }

                _db.Categories.Remove(category); //Either we don't delete Categories with Products or we Uncategorize the Products
            await _db.SaveChangesAsync();

            return true;
        }
        private async Task<bool> CategoryNameExistsAsync(string name)
        {
            return await _db.Categories.AnyAsync(c => c.Name == name);
        }
    }
}
