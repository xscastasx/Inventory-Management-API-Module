using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces.AttributeDefinitions
{
    public interface IAttributeDefinitionFactory
    {
        AttributeDefinition Create(AttributeDefinitionCreateDTO dto); //Abstract method for Creating an AttributeDefinition
        AttributeDefinition CreateSystemStock(int productTypeId); //Abstract method for Creating System Attributes, only stock for now
    }
}
