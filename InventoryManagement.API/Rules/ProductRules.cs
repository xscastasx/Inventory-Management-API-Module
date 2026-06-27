using InventoryManagement.API.Data;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Rules
{
    public class ProductRules : IProductRules
    {
        private readonly AppDbContext _db;

        public ProductRules(AppDbContext db)
        {
            _db = db;
        }
        public async Task<bool> CanDeleteAsync(int productId)
        {
            return !await ProductHasStock(productId);
        }
        private async Task<bool> ProductHasStock(int productId)
        {
            return await _db.AttributeValues
                .AnyAsync(av =>
                    av.ProductId == productId &&
                    av.AttributeDefinition.Name == "Stock" &&
                    av.Value != null &&
                    av.Value != "" &&
                    Convert.ToInt32(av.Value) > 0);
        }
    }

}
