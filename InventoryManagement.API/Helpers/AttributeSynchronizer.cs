using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace InventoryManagement.API.Helpers
{
    /// <summary>
    /// When a Product Type receives a new Definition, this will help the different Products in it to know
    /// </summary>
    public class AttributeSynchronizer
    {
        #region Fields
        private readonly AppDbContext _db;
        private readonly ITenantContext _tenant;
        private readonly IMessageCatalog _message;
        #endregion

        #region Constructor
        public AttributeSynchronizer(AppDbContext db, ITenantContext tenant, IMessageCatalog message)
        {
            _db = db;
            _tenant = tenant;
            _message = message;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Method for Syncing the Product Type with the newest version of it
        /// </summary>
        /// <param name="productTypeId"></param>
        /// <returns></returns>
        public async Task<Result<ProductType>> SyncProductTypeAsync(int productTypeId)
        {
            var productType = await _db.ProductTypes
                .Include(pt => pt.AttributeDefinitions)
                .Include(pt => pt.Products)
                    .ThenInclude(p => p.AttributeValues)
                .FirstOrDefaultAsync(pt => pt.Id == productTypeId);

            if (productType == null)
                return Result<ProductType>.Failure(new List<Error> 
                {
                    Error.NotFound("ProductType.NotFound", _message.NotFound("Product tpye")) 
                });

            // 1. Tenant ownership check
            if (productType.ClientId != _tenant.ClientId)
            {
                return Result<ProductType>.Failure(new List<Error>
                    {
                    Error.Unauthorized("Tenant.Mismatch", _message.TenantMismatch())
                    }
                );
            }

            // 2. Ensure all definitions belong to same tenant
            if (productType.AttributeDefinitions.Any(d => d.ClientId != _tenant.ClientId))
            {
                return Result<ProductType>.Failure(new List<Error>
                {
                    Error.Conflict("Tenant.DefinitionMismatch", _message.TenantMismatchConflict("Attribute definitions"))
                });
            }

            // 3. Ensure all products belong to same tenant
            if (productType.Products.Any(p => p.ClientId != _tenant.ClientId))
            {
                return Result<ProductType>.Failure(new List<Error>
                {
                    Error.Conflict("Tenant.ProductMismatch", _message.TenantMismatchConflict("Product"))
                });
            }

            // 4. Sync attributes
            foreach (var product in productType.Products)
            {
                SyncProductAttributes(product, productType.AttributeDefinitions);
            }

            await _db.SaveChangesAsync();

            return Result<ProductType>.Success(productType);
        }

        /// <summary>
        /// Method for adding or deleting Definitions from a Product after a Product Type update
        /// </summary>
        /// <param name="product"></param>
        /// <param name="definitions"></param>
        private void SyncProductAttributes(Product product, List<AttributeDefinition> definitions)
        {
            // Add missing AttributeValues
            foreach (var def in definitions)
            {
                if (!product.AttributeValues.Any(av => av.AttributeDefinitionId == def.Id))
                {
                    product.AttributeValues.Add(new AttributeValue
                    {
                        AttributeDefinitionId = def.Id,
                        ClientId = product.ClientId,
                        Value = null
                    });
                }
            }

            // Remove AttributeValues for deleted definitions
            product.AttributeValues.RemoveAll(av =>
                !definitions.Any(def => def.Id == av.AttributeDefinitionId));
        }
        #endregion
    }
}
