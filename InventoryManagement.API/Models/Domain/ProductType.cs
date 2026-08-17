using InventoryManagement.API.Interfaces;
using System.Diagnostics.Contracts;

namespace InventoryManagement.API.Models.Domain
{
    public class ProductType : IEntityWithName, IHasId, ITenantOwned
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
        public int CategoryId { get; set; } //Foreign key that links to a CategoryId
        public Category Category { get; set; } //A ProductType belongs to a Category

        public List<AttributeDefinition> AttributeDefinitions { get; set; } = new(); //A ProductType can have many AttDefinitions
        public List<Product> Products { get; set; } = new(); //A ProductType can have many Products
    }
}
