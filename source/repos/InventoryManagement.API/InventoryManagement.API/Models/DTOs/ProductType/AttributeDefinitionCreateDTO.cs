using InventoryManagement.API.Domain;

namespace InventoryManagement.API.Models
{
    public class AttributeDefinitionCreateDTO
    {
        public string Name { get; set; } = string.Empty;
        public AttributeDataType DataType { get; set; }
        public bool IsRequired { get; set; }
    }
}
