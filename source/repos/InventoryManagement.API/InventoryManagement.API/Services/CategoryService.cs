using InventoryManagement.API.Data;
using InventoryManagement.API.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    public class CategoryService
    {
        private readonly AppDbContext _db;

        public CategoryService(AppDbContext db)
        {
            _db = db;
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
        public async Task<bool> CategoryNameExistsAsync(string name)
        {
            return await _db.Categories.AnyAsync();
        }
    }
}
