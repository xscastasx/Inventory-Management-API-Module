using InventoryManagement.API.Data;
using InventoryManagement.API.Interfaces.ProductTypes;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Rules
{
    public class ProductTypeRules : IProductTypeRules
    {
        private readonly AppDbContext _db;

        public ProductTypeRules(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> CanDeleteAsync(int productTypeId) //Returns true if the ProductType has no Products, allowing delete
        {
            if (await ProductTypeHasProducts(productTypeId))
                return false;

            return true;
        }

        private async Task<bool> ProductTypeHasProducts(int productTypeId) //Returns true if the ProductType has Products
        {
            return await _db.Products
                .AnyAsync(p => p.ProductTypeId == productTypeId);
        }

        public async Task<bool> ProductTypeExistsAsync(int id) //Helper to validate the existence of a ProductType
        {
            return await _db.ProductTypes.AnyAsync(t => t.Id == id);
        }
        public async Task<bool> ProductTypeNameExistsAsync(string name)
        {
            return await _db.ProductTypes
                .AnyAsync(x => x.Name == name);
        }
        public async Task<bool> ProductTypeHasDefinitionsAsync(int id) //Helper to validate if a ProductType has any AttributeDefinition assigned
        {
            return await _db.ProductTypes
                .Where(pt => pt.Id == id)
                .AnyAsync(pt => pt.AttributeDefinitions.Any());
        }
    }

}
