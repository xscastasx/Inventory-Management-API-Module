namespace InventoryManagement.API.Models
{
    public class ProductUpdateDTO //DTO for Updating a Product
    {
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        public int? Stock { get; set; }
    }
}
