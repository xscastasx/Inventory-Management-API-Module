using InventoryManagement.API.Exceptions;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Mappers
{
    public static class ProductMapper
    {
        public static ProductReadDTO ToReadDTO(Product p)
        {
            return new ProductReadDTO
            {
                Id = p.Id,
                Name = p.Name,

                CategoryName = p.ProductType.Category?.Name ?? "",
                ProductTypeName = p.ProductType?.Name ?? "",

                Attributes = p.AttributeValues.Select(av => new AttributeReadDTO
                {
                    AttributeDefinitionId = av.AttributeDefinitionId,
                    Name = av.AttributeDefinition.Name,
                    DataType = av.AttributeDefinition.DataType,

                    Value = av.Value,
                    ValueNumber = av.ValueNumber,
                    ValueBoolean = av.ValueBoolean,
                    ValueDate = av.ValueDate
                }).ToList()
            };
        }
    }
}