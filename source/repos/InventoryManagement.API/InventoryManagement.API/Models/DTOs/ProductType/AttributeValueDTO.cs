using InventoryManagement.API.Domain;

namespace InventoryManagement.API.Models
{
    public class AttributeValueDTO
    {
        public int AttributeDefinitionId { get; set; }

        public string Value { get; set; }
    }
}
