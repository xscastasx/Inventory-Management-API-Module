using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;

/// <summary>
/// Class that defines the Category model
/// </summary>
public class Category : IEntityWithName, IHasId, ITenantOwned
{
    #region Properties
    public int Id { get; set; } //Primary key
    public string Name { get; internal set; } = string.Empty;
    public Guid ClientId   { get; set; }
    public Client Client { get; set; }

    string IEntityWithName.Name //The name for the interface
    {
        get => Name;
        set => Name = value;
    }

    public List<ProductType> ProductTypes { get; set; } = new(); //Links many ProductTypes to the Category

    public List<Product> Products => ProductTypes
    .SelectMany(pt => pt.Products)
    .ToList();
    #endregion
}

