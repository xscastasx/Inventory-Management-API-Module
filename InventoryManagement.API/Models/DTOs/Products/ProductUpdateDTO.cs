using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Models
{
    /// <summary>
    /// DTO used when Updating a Product
    /// </summary>
    public class ProductUpdateDTO : IHasNameUpdate //DTO for Updating a Product
    {
        #region Properties
        public string? Name { get; set; }
        public List<AttributeValueDTO>? attributeValues { get; set; }
        #endregion
    }
}
