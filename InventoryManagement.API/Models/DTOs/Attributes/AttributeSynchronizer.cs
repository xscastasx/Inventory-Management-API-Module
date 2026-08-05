using InventoryManagement.API.Configuration;
using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Models.DTOs.Attributes
{
    public class AttributeSynchronizer
    {
        private readonly AppDbContext _db;

        public AttributeSynchronizer(AppDbContext db)
        {
            _db = db;
        }

        public async Task SyncProductTypeAsync(int productTypeId)
        {
            var productType = await _db.ProductTypes
                .Include(pt => pt.AttributeDefinitions)
                .Include(pt => pt.Products)
                    .ThenInclude(p => p.AttributeValues)
                .FirstAsync(pt => pt.Id == productTypeId);

            foreach (var product in productType.Products)
            {
                SyncProductAttributes(product, productType.AttributeDefinitions);
            }

            await _db.SaveChangesAsync();
        }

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
                        Value = null
                    });
                }
            }

            // Remove AttributeValues for deleted definitions
            product.AttributeValues.RemoveAll(av =>
                !definitions.Any(def => def.Id == av.AttributeDefinitionId));
        }
    }
}
