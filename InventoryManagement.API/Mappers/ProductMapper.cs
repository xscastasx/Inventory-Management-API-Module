using InventoryManagement.API.Exceptions;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Mappers
{
    public static class ProductMapper
    {
        public static ProductReadDTO ToReadDTO(Product p) //Maps from entity to DTO for Controller
        {
            return new ProductReadDTO
            {
                Id = p.Id,
                Name = p.Name,
                ProductType = p.ProductType?.Name ?? "",

                Attributes = p.AttributeValues
    .Where(v =>
        (v.AttributeDefinition.DataType == AttributeDataType.Text && v.Value != null) ||
        (v.AttributeDefinition.DataType == AttributeDataType.Number && v.ValueNumber != null) ||
        (v.AttributeDefinition.DataType == AttributeDataType.Boolean && v.ValueBoolean != null) ||
        (v.AttributeDefinition.DataType == AttributeDataType.Date && v.ValueDate != null)
    )
    .Select(MapAttributeValue)
    .ToList()
            };
        }

        private static AttributeValueDTO MapAttributeValue(AttributeValue v)
        {
            var dto = new AttributeValueDTO
            {
                AttributeDefinitionId = v.AttributeDefinitionId,
                Name = v.AttributeDefinition.Name,
                DataType = v.AttributeDefinition.DataType
            };

            switch (v.AttributeDefinition.DataType)
            {
                case AttributeDataType.Text:
                    dto.Value = v.Value;
                    break;

                case AttributeDataType.Number:
                    dto.ValueNumber = v.ValueNumber;
                    break;

                case AttributeDataType.Boolean:
                    dto.ValueBoolean = v.ValueBoolean;
                    break;

                case AttributeDataType.Date:
                    dto.ValueDate = v.ValueDate;
                    break;
            }

            return dto;
        }



    }
}