using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Mappers
{
    public class AttributeValueMapper
    {
        public static AttributeReadDTO ToReadDTO(AttributeValue attributeValue)
        {
            return new AttributeReadDTO
            {
                Id = attributeValue.Id,
                Product = attributeValue.Product.Name,
                AttributeDefinition = attributeValue.AttributeDefinition.Name,
                Value = attributeValue.Value,
                ValueNumber = attributeValue.ValueNumber,
                ValueBoolean = attributeValue.ValueBoolean,
            };
        }
    }
}
