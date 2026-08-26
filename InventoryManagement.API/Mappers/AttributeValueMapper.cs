using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Mappers
{
    /// <summary>
    /// Maps Attribute Values to AttributeReadDTO
    /// </summary>
    public class AttributeValueMapper
    {
        /// <summary>
        /// Method for mapping an AttributeValue to a ReadDTO
        /// </summary>
        /// <param name="attributeValue"></param>
        /// <returns>An AttributeReadDTO</returns>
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
