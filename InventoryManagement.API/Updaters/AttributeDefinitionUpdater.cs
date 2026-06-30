using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Updaters
{
    public class AttributeDefinitionUpdater : IAttributeDefinitionUpdater
    {
        private readonly ServiceHelpers _helpers;

        public AttributeDefinitionUpdater(ServiceHelpers helpers)
        {
            _helpers = helpers;
        }

        public void ApplyUpdates(AttributeDefinition def, AttributeDefinitionUpdateDTO dto)
        {
            if (dto.Name != null)
                def.Name = dto.Name.Trim();

            if (dto.DataType != null)
                def.DataType = _helpers.MapToEnum(dto.DataType);

            if (dto.IsRequired.HasValue)
                def.IsRequired = dto.IsRequired.Value;
        }
    }

}
