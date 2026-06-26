using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces
{
    public interface IAttributeValueBuilder
    {
        void AssignTypedValue(AttributeDefinition def, AttributeValueDTO dto, AttributeValue value);
    }

}
