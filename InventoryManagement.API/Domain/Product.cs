using InventoryManagement.API.Models;
using System;

namespace InventoryManagement.API.Domain
{
    public class Product
    {
        public int Id { get; set; } //Primary Key
        public string Name { get; set; } = string.Empty; //Required and Unique
        public decimal Price { get; set; } //Required
        public int Stock { get; set; } //Required

        public int CategoryId { get; set; } //Foreign Key
        public Category? Category { get; set; }

        public int ProductTypeId { get; set; } //Foreign Key
        public ProductType? ProductType { get; set; }

        public List<ProductAttributeValue> AttributeValues { get; set; } = new(); //This will come from ProductType

        public Product() { }

        // Optional convenience constructor
        public Product(string name, decimal price, int stock)
        {
            Name = name;
            Price = price;
            Stock = stock;
        }
    }

}
