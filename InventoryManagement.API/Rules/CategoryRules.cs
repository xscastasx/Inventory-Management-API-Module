using InventoryManagement.API.Data;
using InventoryManagement.API.Interfaces.Categories;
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
        public async Task<bool> CanDeleteAsync(int categoryId) //If Category has no ProductTypes then Category can be deleted
        {
            return !await CategoryHasProductTypes(categoryId);
        }

        private async Task<bool> CategoryHasProductTypes(int categoryId) //Returns true if the Category has ANY ProductType
        {
            return await _db.ProductTypes
                .AnyAsync(pt => pt.CategoryId == categoryId);
        }


    }
}
