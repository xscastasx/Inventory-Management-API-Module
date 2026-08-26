#region Using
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
using InventoryManagement.API.Models.DTOs.Attributes;
#endregion

namespace InventoryManagement.API.Factory
{
    /// <summary>
    /// Factory for Products
    /// </summary>
    public class ProductFactory : IProductFactory
    {
        #region Fields
        private readonly AppDbContext _db;
        private readonly IAttributeValueBuilder _builder;
        private readonly IMessageCatalog _message;
        private readonly AttributeValuesCreationValidator _validator;
        private readonly ITenantContext _tenant;
        #endregion

        #region Constructor
        public ProductFactory(AppDbContext db, IAttributeValueBuilder builder, IMessageCatalog message, IAttributeValueRules valueRules,
            AttributeValuesCreationValidator validator, ITenantContext tenant)
        {
            _db = db;
            _builder = builder;
            _message = message;
            _validator = validator;
            _tenant = tenant;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Method for creating a Product
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<Result<Product>> CreateAsync(ProductCreateDTO dto)
        {
            var productType = await _db.ProductTypes
                .Include(pt => pt.AttributeDefinitions)
                .Where(pt => pt.ClientId == _tenant.ClientId)
                .FirstAsync(pt => pt.Id == dto.ProductTypeId); //Needed for knowing what Attribute Definitions the Product needs

            if (productType == null)
            {
                return Result<Product>.Failure(new List<Error> 
                {
                    Error.Unauthorized("Unauthorized.Error", _message.TenantMismatchConflict("product type"))
                });
            }

            var product = new Product //Starts building the Product
            {
                Name = dto.Name,
                ClientId = _tenant.ClientId,
                ProductTypeId = dto.ProductTypeId,
                AttributeValues = new List<AttributeValue>() //Empty for now but neeeded to assing the different values
            };

            var model = new AttributeValuesCreationModel //Wraps the Values DTOs to be assigned and validated
            {
                Product = product,
                Dtos = dto.Attributes
            };

            var validation = await _validator.ValidateAsync(model); //Validates the Attribute Values 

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

                // User-defined attributes
                var dtoValue = dto.Attributes
                    .First(a => a.AttributeDefinitionId == def.Id); // Safe because validator guarantees existence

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
        #endregion
    }
}
