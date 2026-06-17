namespace InventoryManagement.API.Models.Domain
{
    public class ProductCreationResult
    {
        public Product? Product { get; set; }
        public ValidationResult Validation { get; set; } = new();
    }

}
