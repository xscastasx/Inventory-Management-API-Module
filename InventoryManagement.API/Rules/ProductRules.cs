using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Products;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Rules
{
    public class ProductRules : IProductRules
    {
        private readonly AppDbContext _db;
        private readonly IProductTypeRules _productTypeRules;
        private readonly IMessageCatalog _message;

        public ProductRules(AppDbContext db, IProductTypeRules productTypeRules, IMessageCatalog messageCatalog)
        {
            _db = db;
            _productTypeRules = productTypeRules;
            _message = messageCatalog;
        }
        public async Task<bool> CanDeleteAsync(int productId) //Returns true if the Product has no stock, allowing delete
        {
            // ProductHasStock returns true when stock > 0. CanDeleteAsync should return
            // true when the product has NO stock, so invert the result.
            return !await ProductHasStock(productId);
        }

        public async Task<bool> ProductNameExistsAsync(string name) //Helper to validate if a Product with a given name exists
        {
            return await _db.Products.AnyAsync(p => p.Name == name);
        }
        private async Task<bool> ProductHasStock(int productId)
        {
            var stockValue = await _db.AttributeValues
                .Where(av =>
                    av.ProductId == productId &&
                    av.AttributeDefinition.Name == "Stock")
                .Select(av => av.Value)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(stockValue))
                return false;

            return int.TryParse(stockValue, out var stock) && stock > 0;
        }

    }

}
