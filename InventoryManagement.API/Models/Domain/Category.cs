using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;

public class Category : IEntityWithName, IHasId, ITenantOwned
{
    public int Id { get; set; } //Mandatory for the Database
    public string Name { get; internal set; } = string.Empty; //The name of the category
    public Guid ClientId   { get; set; }
    public Client Client { get; set; }

    string IEntityWithName.Name
    {
        get => Name;
        set => Name = value;
    }

    public List<ProductType> ProductTypes { get; set; } = new(); //Links many ProductTypes to the Category

    public List<Product> Products => ProductTypes //Optional but helpful
    .SelectMany(pt => pt.Products)
    .ToList();

}

