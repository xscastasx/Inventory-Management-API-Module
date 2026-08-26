using InventoryManagement.API.Models.DTOs.ProductType;
using InventoryManagement.API.Models.DTOs.Attributes;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Mappers
{
    /// <summary>
    /// Maps a ProductType
    /// </summary>
    public static class ProductTypeMapper
    {
        #region Methods
        /// <summary>
        /// Method for mapping a ProducType to a ProductTypeReadDTO
        /// </summary>
        /// <param name="type"></param>
        /// <returns>A ProductTypeReadDTO</returns>
        public static ProductTypeReadDTO ToReadDTO(ProductType type)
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
        #endregion
    }
}
