using InventoryManagement.API.Data;
using InventoryManagement.API.Exceptions;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces.AttributeValues;
using InventoryManagement.API.Interfaces.Products;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Updaters
{
    public class ProductUpdater : IProductUpdater
    {
        private readonly ServiceHelpers _helpers;
        private readonly IAttributeValueBuilder _builder;
        private readonly IProductRules _rules;

        public ProductUpdater(ServiceHelpers helpers, IAttributeValueBuilder builder, IProductRules rules)
        {
            _builder = builder;
            _helpers = helpers;
            _rules = rules;
        }

        public async Task<Product> ApplyUpdateAsync(Product product, ProductUpdateDTO dto)
        {
            // Update name
            if (dto.Name is not null)
            {
                if (await _rules.ProductNameExistsAsync(dto.Name))
                    throw new ConflictException("A product with that name already exists.");

                product.Name = dto.Name;
            }

            // Update attributes DON'T LOOK AT THIS ONE, I'M THINKING ABOUT PUTTING THIS IN IT'S OWN UPDATER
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

            return product;
        }

    }
}
