using InventoryManagement.API.Models;
using System;

namespace InventoryManagement.API.Domain
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int ProductTypeId { get; set; }
        public ProductType? ProductType { get; set; }

        public List<ProductAttributeValue> AttributeValues { get; set; } = new();


        // EF Core requires this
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
