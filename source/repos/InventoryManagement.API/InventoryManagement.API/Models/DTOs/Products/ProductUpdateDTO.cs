namespace InventoryManagement.API.Models
{
    public class ProductUpdateDTO
    {
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        public int? Stock { get; set; }
    }
}
