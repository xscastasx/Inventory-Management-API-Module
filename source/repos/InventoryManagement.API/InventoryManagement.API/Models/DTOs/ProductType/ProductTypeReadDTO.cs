namespace InventoryManagement.API.Models
{
    public class ProductTypeReadDTO //DTO for Reading a Product Type
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<AttributeDefinitionReadDTO> Attributes { get; set; } = new();
    }
}
