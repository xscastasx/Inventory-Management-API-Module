using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Models.DTOs.Products
{
    public class ProductDTO
    {
        public int Id { get; set; }
        public string ProductTypeName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public List<AttributeValueDTO> AttributeValues { get; set; } = new();
    }
}
