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

                Category = p.ProductType.Category?.Name ?? "",
                ProductType = p.ProductType?.Name ?? "",

                Attributes = p.AttributeValues.Select(MapAttributeValue).ToList()

            };
        }

        private static AttributeReadDTO MapAttributeValue(AttributeValue av) //Needed to map Values into the ProductReadDTO
        {
            var def = av.AttributeDefinition;

            var dto = new AttributeReadDTO
            {
                AttributeDefinitionId = def.Id,
                Name = def.Name,
                DataType = def.DataType
            };

            switch (def.DataType)
            {
                case AttributeDataType.Text:
                case AttributeDataType.Dropdown:
                    dto.Value = av.Value;
                    break;

                case AttributeDataType.Number:
                case AttributeDataType.Decimal:
                    dto.ValueNumber = av.ValueNumber;
                    break;

                case AttributeDataType.Boolean:
                    dto.ValueBoolean = av.ValueBoolean;
                    break;

                case AttributeDataType.Date:
                    dto.ValueDate = av.ValueDate;
                    break;

                default:
                    throw new NotSupportedException($"Unsupported data type: {def.DataType}");
            }

            return dto;
        }

    }
}