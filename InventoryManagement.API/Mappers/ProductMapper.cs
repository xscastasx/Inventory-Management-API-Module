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
                Price = p.Price,
                Stock = p.Stock,

                CategoryName = p.Category?.Name ?? "",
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
        public static Product ToEntity(ProductCreateDTO dto)
        {
            return new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock,
                CategoryId = dto.CategoryId,
                ProductTypeId = dto.ProductTypeId,

                // AttributeValues are NOT created here
                AttributeValues = new List<AttributeValue>()
            };
        }
    }
}