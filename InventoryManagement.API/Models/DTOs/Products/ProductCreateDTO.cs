using InventoryManagement.API.Models.DTOs.Attributes;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.API.Models
{
    public class ProductCreateDTO //DTO for Creating a Product 
    {
        public required string Name { get; set; }
        public required decimal Price { get; set; }
        public required int Stock { get; set; }
        public int CategoryId { get; set; } //Foreing key for Category
        public int ProductTypeId { get; set; } //Foreing key for ProductType
        public List<AttributeValueDTO> Attributes { get; set; } = new(); //Contains the attributes for the Product

    }

}
