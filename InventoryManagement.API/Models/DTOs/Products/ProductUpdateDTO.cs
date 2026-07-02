using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Models
{
    public class ProductUpdateDTO : IHasNameUpdate //DTO for Updating a Product
    {
        public string? Name { get; set; }
        public List<AttributeValueDTO>? attributeValues { get; set; }
        
    }
}
