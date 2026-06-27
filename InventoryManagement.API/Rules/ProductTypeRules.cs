using InventoryManagement.API.Data;
using InventoryManagement.API.Interfaces;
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

        public async Task<bool> CanDeleteAsync(int productTypeId)
        {
            // 1. Cannot delete if it has products
            if (await ProductTypeHasProducts(productTypeId))
                return false;

            // 2. Cannot delete if any product has stock
            if (await ProductTypeHasProductsWithStock(productTypeId))
                return false;

            return true;
        }

        private async Task<bool> ProductTypeHasProducts(int productTypeId)
        {
            return await _db.Products
                .AnyAsync(p => p.ProductTypeId == productTypeId);
        }

        private async Task<bool> ProductTypeHasProductsWithStock(int productTypeId)
        {
            return await _db.AttributeValues
                .AnyAsync(av =>
                    av.AttributeDefinition.Name == "Stock" &&
                    av.Product.ProductTypeId == productTypeId &&
                    av.Value != null &&
                    av.Value != "" &&
                    Convert.ToInt32(av.Value) > 0);
        }
    }

}
