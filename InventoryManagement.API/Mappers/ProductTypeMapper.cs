using InventoryManagement.API.Models.DTOs.ProductType;
using InventoryManagement.API.Models.DTOs.Attributes;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Mappers
{
    public static class ProductTypeMapper
    {
        public static ProductTypeReadDTO ToReadDTO(ProductType type) //Maps the Entity to a DTO as to not expose anything
        {
            return new ProductTypeReadDTO
            {
                Id = type.Id,
                Name = type.Name,
                Category = type.Category.Name,
                Attributes = type.AttributeDefinitions
                    .Select(a => new AttributeDefinitionReadDTO
                    {
                        Id = a.Id,
                        Name = a.Name,
                        DataType = a.DataType.ToString(),
                        IsRequired = a.IsRequired
                    })
                    .ToList()
            };
        }
    }
}
