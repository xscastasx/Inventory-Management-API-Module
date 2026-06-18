using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Mappers
{
    /// <summary>
    /// Maps AttributeDefinition domain models to read DTOs.
    /// </summary>
    public static class AttributeDefinitionMapper
    {
        public static AttributeDefinitionReadDTO ToReadDTO(AttributeDefinition model)
        {
            if (model == null)
                return null;

            return new AttributeDefinitionReadDTO
            {
                Id = model.Id,
                Name = model.Name,
                DataType = model.DataType.ToString(), // enum → string
                IsRequired = model.IsRequired,
                
            };
        }

        public static List<AttributeDefinitionReadDTO> ToReadDTOList(IEnumerable<AttributeDefinition> models)
        {
            return models?
                .Select(ToReadDTO)
                .ToList();
        }
    }
}
