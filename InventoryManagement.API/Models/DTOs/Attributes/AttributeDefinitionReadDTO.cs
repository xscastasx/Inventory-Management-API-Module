using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Models.DTOs.Attributes
{
    /// <summary>
    /// DTO used when Reading an Attribute Definition
    /// </summary>
    public class AttributeDefinitionReadDTO
    {
        #region Properties
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ProductType {  get; set; } = string.Empty;
        public string DataType { get; set; }
        public bool IsRequired { get; set; }
        #endregion
    }
}
