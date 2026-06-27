using InventoryManagement.API.Data;
using InventoryManagement.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Rules
{
    public class CategoryRules : ICategoryRules
    {
        private readonly AppDbContext _db;

        public CategoryRules(AppDbContext db)
        {
            _db = db;
        }
        public async Task<bool> CanDeleteAsync(int categoryId)
        {
            return !await CategoryHasProductTypes(categoryId);
        }

        private async Task<bool> CategoryHasProductTypes(int categoryId)
        {
            return await _db.ProductTypes
                .AnyAsync(pt => pt.CategoryId == categoryId);
        }


    }
}
