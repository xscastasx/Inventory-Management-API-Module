using InventoryManagement.API.Domain;

namespace InventoryManagement.API.Models
{
    public class AttributeReadDTO
    {
        public int AttributeDefinitionId { get; set; }
        public string Name { get; set; } = string.Empty;
        public AttributeDataType DataType { get; set; }

        public string? ValueString { get; set; }
        public decimal? ValueNumber { get; set; }
        public bool? ValueBoolean { get; set; }
        public DateTime? ValueDate { get; set; }
    }
}
