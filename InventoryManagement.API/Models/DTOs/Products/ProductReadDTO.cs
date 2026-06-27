using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Models
{
    public class ProductReadDTO //DTO for Reading a Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ProductType { get; set; } = string.Empty;
        public List<AttributeReadDTO> Attributes { get; set; } = new();

        public string Category{ get; set; } = string.Empty;
    }

}
