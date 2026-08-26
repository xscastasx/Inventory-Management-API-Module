using InventoryManagement.API.Exceptions;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Mappers
{
    /// <summary>
    /// Maps a Product, including the AttributeValues of said Product
    /// </summary>
    public static class ProductMapper
    {
        #region Methods
        /// <summary>
        /// Method for mapping a Product to a ProductReadDTO
        /// </summary>
        /// <param name="p"></param>
        /// <returns>A ProductReadDTO</returns>
        public static ProductReadDTO ToReadDTO(Product p)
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

        /// <summary>
        /// Maps an AttibuteValue to a AttributeValueDTO, used for the List in the Product mapping
        /// </summary>
        /// <param name="v"></param>
        /// <returns>An AttributeValueDTO</returns>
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
        #endregion
    }
}