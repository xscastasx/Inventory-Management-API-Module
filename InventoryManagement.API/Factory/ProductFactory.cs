using FluentValidation;
using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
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
        public async Task<Product> CreateAsync(ProductCreateDTO dto)
        {
            var productType = await _db.ProductTypes
                .Include(pt => pt.AttributeDefinitions)
                .FirstAsync(pt => pt.Id == dto.ProductTypeId);

            var product = new Product
            {
                Name = dto.Name,
                ProductTypeId = dto.ProductTypeId,
                AttributeValues = new List<AttributeValue>()
            };

            foreach (var def in productType.AttributeDefinitions)
            {
                var dtoValue = dto.Attributes
    .FirstOrDefault(a => a.AttributeDefinitionId == def.Id);

                if (dtoValue is null)
                    throw new ValidationException($"Missing value for attribute '{def.Name}'.");

                var attributeValue = new AttributeValue
                {
                    AttributeDefinitionId = def.Id
                };

                _builder.AssignTypedValue(def, dtoValue, attributeValue);

                product.AttributeValues.Add(attributeValue);
            }

            return product;
        }


    }
}
