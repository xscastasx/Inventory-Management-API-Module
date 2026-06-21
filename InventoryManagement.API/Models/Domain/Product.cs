using InventoryManagement.API.Models;
using System;

namespace InventoryManagement.API.Models.Domain
{
    public class Product
    {
        public int Id { get; set; } //Primary Key
        public string Name { get; set; } = string.Empty; //Required and Unique

        public int ProductTypeId { get; set; } //Foreign Key
        public ProductType? ProductType { get; set; }

        public List<AttributeValue> AttributeValues { get; set; } = new(); //Assigned at creation

        public Product() { }
    }

}
