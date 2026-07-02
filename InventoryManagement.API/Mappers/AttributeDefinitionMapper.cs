using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Mappers
{
    /// <summary>
    /// Maps AttributeDefinition domain models to read DTOs.
    /// </summary>
    public static class AttributeDefinitionMapper
    {
        public static AttributeDefinitionReadDTO ToReadDTO(AttributeDefinition definition)
        {
            return new AttributeDefinitionReadDTO //Maps to a ReadDTO
            {
                Id = definition.Id,
                Name = definition.Name,
                ProductType = definition.ProductType.Name,
                DataType = definition.DataType.ToString(), // enum → string
                IsRequired = definition.IsRequired,
            };
        }

        public static List<AttributeDefinitionReadDTO> ToReadDTOList(IEnumerable<AttributeDefinition> models)
        {
            return models
                .Select(ToReadDTO)
                .ToList();
        }
    }
}
