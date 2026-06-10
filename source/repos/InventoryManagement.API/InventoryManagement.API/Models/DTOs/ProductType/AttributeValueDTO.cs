using InventoryManagement.API.Domain;

namespace InventoryManagement.API.Models
{
    public class AttributeValueDTO
    {
        public int AttributeDefinitionId { get; set; }

        public string? ValueString { get; set; }
        public decimal? ValueNumber { get; set; }
        public bool? ValueBoolean { get; set; }
        public DateTime? ValueDate { get; set; }
    }
}
