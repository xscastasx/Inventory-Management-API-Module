namespace InventoryManagement.API.Models
{
    public class ProductSortDTO //DTO for sorting a Product
    {
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; } //If false then sorts ascending

    }
}
