using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces
{
    public interface IAttributeDefinitionUpdater
    {
        void ApplyUpdates(AttributeDefinition def, AttributeDefinitionUpdateDTO dto);
    }
}
