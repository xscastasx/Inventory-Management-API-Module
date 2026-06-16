using InventoryManagement.API.Domain;

namespace InventoryManagement.API.Models
{
    public class AttributeDefinitionReadDTO //DTO for Reading the definition of an attribute
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DataType { get; set; }
        public bool IsRequired { get; set; }
    }
}
