using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Models.DTOs.Attributes
{
    /// <summary>
    /// DTO used for Reading an Attribute Value
    /// </summary>
    public class AttributeReadDTO
    {
        #region Properties
        public int Id { get; set; }
        public string Product {  get; set; }
        public string AttributeDefinition { get; set; }
        public int AttributeDefinitionId { get; set; }
        public string Name { get; set; }
        public AttributeDataType DataType { get; set; }

        public string Value { get; set; }
        public decimal? ValueNumber { get; set; }
        public bool? ValueBoolean { get; set; }
        public DateTime? ValueDate { get; set; }
        #endregion
    }

}
