using System.Diagnostics.Contracts;

namespace InventoryManagement.API.Models.Domain
{
    public class ProductType
    {
        public int Id { get; set; } //Primary Key
        public string Name { get; set; } = string.Empty; //Required and Unique
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public List<AttributeDefinition> AttributeDefinitions { get; set; } = new(); 
        public List<Product> Products { get; set; } = new();
    }
}
