using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeValues;
using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Interfaces.Products;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Updaters
{
    /// <summary>
    /// Updater for Product
    /// </summary>
    public class ProductUpdater : EntityUpdater<Product, ProductUpdateDTO>, IProductUpdater
    {
        #region Fields
        private readonly IAttributeValueService _attributeValueService;
        #endregion

        #region Constructor
        public ProductUpdater(AppDbContext db, IValidator<ProductUpdateDTO> validator, IMessageCatalog message,
            IAttributeValueService attributeValueService, ITenantContext tenant)
            : base(db, validator, message, tenant)
        {
            _attributeValueService = attributeValueService;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Applies updates specific to Product
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="dto"></param>
        protected override void ApplyEntitySpecificUpdates(Product entity, ProductUpdateDTO dto)
        {
            if (dto.attributeValues != null)
            {
                _attributeValueService.UpdateAttributeValuesAsync(entity, dto.attributeValues).GetAwaiter().GetResult();
            }
        }
        #endregion
    }

}
/*// Update attributes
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
