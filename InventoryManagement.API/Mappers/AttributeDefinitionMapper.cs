using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Mappers
{
    /// <summary>
    /// Maps AttributeDefinition domain models to read DTOs.
    /// </summary>
    public static class AttributeDefinitionMapper
    {
        #region Methods
        /// <summary>
        /// Method that maps an Attribute Definition to a single DTO
        /// </summary>
        /// <param name="definition"></param>
        /// <returns>AttributeDefinitionReadDTO</returns>
        public static AttributeDefinitionReadDTO ToReadDTO(AttributeDefinition definition)
        {
            return new AttributeDefinitionReadDTO //Maps to a ReadDTO
            {
                Id = definition.Id,
                Name = definition.Name,
                ProductType = definition.ProductType.Name,
                DataType = definition.DataType.ToString(), // enum → string
                IsRequired = definition.IsRequired,
            };
        }

        /// <summary>
        /// Method that maps a List of Attribute Definitions to a List of DTOs
        /// </summary>
        /// <param name="models"></param>
        /// <returns>A List of AttributeDefinitionReadDTO</returns>
        public static List<AttributeDefinitionReadDTO> ToReadDTOList(IEnumerable<AttributeDefinition> models)
        {
            return models
                .Select(ToReadDTO)
                .ToList();
        }
        #endregion
    }
}
