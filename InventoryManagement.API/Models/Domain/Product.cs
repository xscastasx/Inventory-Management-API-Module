using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models;
using System;

namespace InventoryManagement.API.Models.Domain
{
    public class Product : IEntityWithName, IHasId, ITenantOwned
    {
        public int Id { get; set; } //Primary Key
        public string Name { get; internal set; } = string.Empty; //Required and Unique
        public Guid ClientId { get; set; }
        public Client Client { get; set; }

        string IEntityWithName.Name
        {
            get => Name;
            set => Name = value;
        }

        public int ProductTypeId { get; set; } //Foreign Key
        public ProductType ProductType { get; set; }

        public List<AttributeValue> AttributeValues { get; set; } = new(); //Assigned at creation

        public Product() { }
    }

}
