using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Models
{
    /// <summary>
    /// DTO used when Reading a Product
    /// </summary>
    public class ProductReadDTO 
    {
        #region Properties
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ProductType { get; set; } = string.Empty;
        public List<AttributeValueDTO> Attributes { get; set; }
        public bool IsMissing =>
            Attributes.Any(a => string.IsNullOrWhiteSpace(a.Value)); //For syncing with new Attribute Definitions
        #endregion
    }

}
