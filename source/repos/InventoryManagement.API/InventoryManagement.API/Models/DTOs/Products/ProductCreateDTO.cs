using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.API.Models
{
    public class ProductCreateDTO
    {
        public required string Name { get; set; }
        public required decimal Price { get; set; }
        public required int Stock { get; set; }
        public int CategoryId { get; set; }
        public int ProductTypeId { get; set; }
        public List<AttributeValueDTO> Attributes { get; set; } = new();

    }

}
