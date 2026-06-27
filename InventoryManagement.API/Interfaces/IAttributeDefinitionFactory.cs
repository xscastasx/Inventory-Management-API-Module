using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces
{
    public interface IAttributeDefinitionFactory
    {
        AttributeDefinition Create(AttributeDefinitionCreateDTO dto);
        AttributeDefinition CreateSystemStock(int productTypeId);
    }
}
