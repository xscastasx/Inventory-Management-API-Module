using InventoryManagement.API.Domain;

namespace InventoryManagement.API.Models
{
    public static class ProductTypeMapper
    {
        public static ProductTypeReadDTO ToReadDTO(ProductType type)
        {
            return new ProductTypeReadDTO
            {
                Id = type.Id,
                Name = type.Name,
                Attributes = type.AttributeDefinitions
                    .Select(a => new AttributeDefinitionReadDTO
                    {
                        Id = a.Id,
                        Name = a.Name,
                        DataType = a.DataType,
                        IsRequired = a.IsRequired
                    })
                    .ToList()
            };
        }
    }
}
