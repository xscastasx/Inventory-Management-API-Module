using InventoryManagement.API.Models.Domain;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public List<ProductType> ProductTypes { get; set; } = new();

    public List<Product> Products => ProductTypes //Optional but helpful
    .SelectMany(pt => pt.Products)
    .ToList();

}

