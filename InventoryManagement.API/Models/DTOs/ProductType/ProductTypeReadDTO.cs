using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Models.DTOs.ProductType
{
    /// <summary>
    /// DTO used when Reading a Product Type
    /// </summary>
    public class ProductTypeReadDTO
    {
        #region Properties
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;

        public List<AttributeDefinitionReadDTO> Attributes { get; set; } = new();
        #endregion
    }
}
