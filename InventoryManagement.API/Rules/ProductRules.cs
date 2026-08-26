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
        #region Fields
        private readonly AppDbContext _db;
        private readonly IProductTypeRules _productTypeRules;
        private readonly IMessageCatalog _message;
        #endregion

        #region Constructor
        public ProductRules(AppDbContext db, IProductTypeRules productTypeRules, IMessageCatalog messageCatalog)
        {
            _db = db;
            _productTypeRules = productTypeRules;
            _message = messageCatalog;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Checks if the Product can be deleted
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        public async Task<bool> CanDeleteAsync(int productId)
        {
            return !await ProductHasStock(productId);
        }

        /// <summary>
        /// Checks if a Product with the name exists
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<bool> ProductNameExistsAsync(string name)
        {
            return await _db.Products.AnyAsync(p => p.Name == name);
        }

        /// <summary>
        /// Checks if the Product has stock
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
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
        #endregion
    }
}
