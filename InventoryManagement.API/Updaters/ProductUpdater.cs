using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Exceptions;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeValues;
using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Interfaces.Products;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.ProductType;

namespace InventoryManagement.API.Updaters
{
    public class ProductUpdater : EntityUpdater<Product, ProductUpdateDTO>, IProductUpdater
    {
        private readonly IAttributeValueService _attributeValueService;

        public ProductUpdater(AppDbContext db, IValidator<ProductUpdateDTO> validator, IMessageCatalog message,
            IAttributeValueService attributeValueService, ITenantContext tenant)
            : base(db, validator, message, tenant)
        {
            _attributeValueService = attributeValueService;
        }

        protected override void ApplyEntitySpecificUpdates(Product entity, ProductUpdateDTO dto)
        {
            // If attribute values were provided in the DTO, delegate update handling to the
            // AttributeValueService which knows how to validate, remove existing values and add new ones.
            if (dto.attributeValues != null)
            {
                // UpdateAttributeValuesAsync is asynchronous; run synchronously here because the
                // updater pipeline is currently synchronous. This will modify the DbContext (remove/add)
                // and the outer service will call SaveAsync() to persist changes.
                _attributeValueService.UpdateAttributeValuesAsync(entity, dto.attributeValues).GetAwaiter().GetResult();
            }
        }
    }

}


/*// Update attributes DON'T LOOK AT THIS ONE, I'M THINKING ABOUT PUTTING THIS IN IT'S OWN UPDATER
            if (dto.attributeValues is not null)
            {
                foreach (var incoming in dto.attributeValues)
                {
                    var existing = product.AttributeValues
                        .FirstOrDefault(av => av.AttributeDefinitionId == incoming.AttributeDefinitionId);

                    if (existing is null)
                        throw new BadRequestException($"AttributeDefinition {incoming.AttributeDefinitionId} does not exist on this product.");

                    // Use your builder to update the typed value
                    _builder.AssignTypedValue(existing.AttributeDefinition, incoming, existing);
                }
            }

            return product;*/
