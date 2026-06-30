using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces.AttributeDefinitions
{
    public interface IAttributeDefinitionUpdater
    {
        void ApplyUpdates(AttributeDefinition def, AttributeDefinitionUpdateDTO dto); //Abstract method for AttributeDefinition Updates
    }
}
