using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Models.DTOs.Attributes
{
    public class AttributeDefinitionReadDTO //DTO for Reading the definition of an attribute
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ProductType {  get; set; } = string.Empty;
        public string DataType { get; set; }
        public bool IsRequired { get; set; }
    }
}
