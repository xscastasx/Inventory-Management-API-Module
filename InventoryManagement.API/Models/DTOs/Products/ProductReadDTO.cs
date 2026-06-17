using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Models
{
    public class ProductReadDTO //DTO for Reading a Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string ProductTypeName { get; set; }
        public List<AttributeReadDTO> Attributes { get; set; } //Is this definition or values?

        public string CategoryName { get; set; } = string.Empty;
    }

}
