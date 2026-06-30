using FluentValidation;
using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces.AttributeValues;
using InventoryManagement.API.Interfaces.Products;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using InventoryManagement.API.Services;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Factory
{
    public class ProductFactory : IProductFactory
    {
        private readonly AppDbContext _db;
        private readonly IAttributeValueBuilder _builder;
        public ProductFactory(AppDbContext db, IAttributeValueBuilder builder)
        {
            _db = db;
            _builder = builder;
        }
        public async Task<Product> CreateAsync(ProductCreateDTO dto) //Factory creates a Product
        {
            var productType = await _db.ProductTypes 
                .Include(pt => pt.AttributeDefinitions)
                .FirstAsync(pt => pt.Id == dto.ProductTypeId); //Needed for knowing what Attribute Definitions the Product needs

            var product = new Product
            {
                Name = dto.Name,
                ProductTypeId = dto.ProductTypeId,
                AttributeValues = new List<AttributeValue>()
            };

            foreach (var def in productType.AttributeDefinitions) //AttributeValues creation begins here
            {
                if (def.IsSystem && def.Name == "Stock") //For now only Stock is System defined
                {
                    var attributeValue = new AttributeValue
                    {
                        AttributeDefinitionId = def.Id
                    };

                    // Use the builder to assign the user-provided initial stock
                    _builder.AssignTypedValue(
                        def,
                        new AttributeValueDTO { Value = dto.InitialStock.ToString() },
                        attributeValue
                    );

                    product.AttributeValues.Add(attributeValue);
                    continue;
                }

                var dtoValue = dto.Attributes
                    .FirstOrDefault(a => a.AttributeDefinitionId == def.Id);

                if (dtoValue is null) //For required values
                    throw new ValidationException($"Missing value for attribute '{def.Name}'.");

                var userAttributeValue = new AttributeValue
                {
                    AttributeDefinitionId = def.Id
                };

                _builder.AssignTypedValue(def, dtoValue, userAttributeValue);

                product.AttributeValues.Add(userAttributeValue);
            }
           
            return product;
        }


    }
}
