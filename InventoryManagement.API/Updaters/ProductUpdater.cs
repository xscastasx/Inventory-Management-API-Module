using FluentValidation;
using InventoryManagement.API.Data;
using InventoryManagement.API.Exceptions;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeValues;
using InventoryManagement.API.Interfaces.Products;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.ProductType;

namespace InventoryManagement.API.Updaters
{
    public class ProductUpdater : EntityUpdater<Product, ProductUpdateDTO>, IProductUpdater
    {
        public ProductUpdater(AppDbContext db, IValidator<ProductUpdateDTO> validator, IMessageCatalog message)
            : base(db, validator, message)
        {
        }

        protected override void ApplyEntitySpecificUpdates(Product entity, ProductUpdateDTO dto)
        {
            // Nothing yet — Category only has Name for now.
            // BaseUpdater already handles Name updates.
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
