namespace InventoryManagement.API.Models.Domain
{
    public class ProductCreationResult
    {
        public Product Product { get; set; } //If a Product was succesfully created it will be stored here
        public ValidationResult Validation { get; set; } = new(); //Whether or not the Product was created
    }

}
