using InventoryManagement.API.Models.DTOs.Attributes;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Mappers
{
    /// <summary>
    /// Maps AttributeDefinition domain models to DTOs and vice versa.
    /// </summary>
    public static class AttributeDefinitionMapper
    {
        public static AttributeDefinitionReadDTO ToDto(AttributeDefinition model)
        {
            if (model == null)
                return null;

            return new AttributeDefinitionReadDTO
            {
                Id = model.Id,
                Name = model.Name,
                DataType = model.DataType,
                IsRequired = model.IsRequired,
                CreatedAt = model.CreatedAt
            };
        }

        public static AttributeDefinition ToModel(AttributeDefinitionReadDTO dto)
        {
            if (dto == null)
                return null;

            return new AttributeDefinition
            {
                Id = dto.Id,
                Name = dto.Name,
                DataType = dto.DataType,
                IsRequired = dto.IsRequired,
                CreatedAt = dto.CreatedAt
            };
        }

        public static IEnumerable<AttributeDefinitionReadDTO> ToDtoList(IEnumerable<AttributeDefinition> models)
        {
            return models?.Select(ToDto).ToList();
        }

        public static IEnumerable<AttributeDefinition> ToModelList(IEnumerable<AttributeDefinitionReadDTO> dtos)
        {
            return dtos?.Select(ToModel).ToList();
        }
    }
}
