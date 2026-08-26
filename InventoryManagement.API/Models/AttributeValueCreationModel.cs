using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Models
{
    /// <summary>
    /// Model for Creating Attribute Values inside the Product Factory
    /// </summary>
    public class AttributeValuesCreationModel
    {
        #region Properties
        public Product Product { get; init; } //The product used in the Product factory
        public List<AttributeValueDTO> Dtos { get; init; }
        #endregion
    }

}
