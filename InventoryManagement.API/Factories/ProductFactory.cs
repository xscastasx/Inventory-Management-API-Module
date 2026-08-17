using FluentValidation;
using InventoryManagement.API.Rules;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeValues;
using InventoryManagement.API.Interfaces.Products;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;
using InventoryManagement.API.Interfaces.Auth;

namespace InventoryManagement.API.Factory
{
    public class ProductFactory : IProductFactory
    {
        private readonly AppDbContext _db;
        private readonly IAttributeValueBuilder _builder;
        private readonly IMessageCatalog _message;
        private readonly AttributeValuesCreationValidator _validator;
        private readonly ITenantContext _tenant;
        public ProductFactory(AppDbContext db, IAttributeValueBuilder builder, IMessageCatalog message, IAttributeValueRules valueRules,
            AttributeValuesCreationValidator validator, ITenantContext tenant)
        {
            _db = db;
            _builder = builder;
            _message = message;
            _validator = validator;
            _tenant = tenant;
        }
        public async Task<Result<Product>> CreateAsync(ProductCreateDTO dto) //Factory creates a Product
        {
            var productType = await _db.ProductTypes
                .Include(pt => pt.AttributeDefinitions)
                .FirstAsync(pt => pt.Id == dto.ProductTypeId); //Needed for knowing what Attribute Definitions the Product needs

            var product = new Product
            {
                Name = dto.Name,
                ClientId = _tenant.ClientId,
                ProductTypeId = dto.ProductTypeId,
                AttributeValues = new List<AttributeValue>()
            };

            var model = new AttributeValuesCreationModel
            {
                Product = product,
                Dtos = dto.Attributes
            };

            var validation = await _validator.ValidateAsync(model);

            if (!validation.IsValid)
            {
                var errors = validation.Errors
                    .Select(e => Error.Validation(e.ErrorCode, e.ErrorMessage))
                    .ToList();

                return Result<Product>.Failure(errors);
            }

            foreach (var def in productType.AttributeDefinitions) //AttributeValues creation begins here
            {
                if (def.IsSystem && def.Name == "Stock") //For now only Stock is System defined
                {
                    var attributeValue = new AttributeValue
                    {
                        AttributeDefinitionId = def.Id,
                        ClientId = _tenant.ClientId,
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

                // User-defined attribute
                var dtoValue = dto.Attributes
                    .First(a => a.AttributeDefinitionId == def.Id); // safe because validator guarantees existence

                var userAttributeValue = new AttributeValue
                {
                    AttributeDefinitionId = def.Id,
                    ClientId = _tenant.ClientId
                };

                _builder.AssignTypedValue(def, dtoValue, userAttributeValue);

                product.AttributeValues.Add(userAttributeValue);
            }

            return Result<Product>.Success(product);
        }


    }
}
