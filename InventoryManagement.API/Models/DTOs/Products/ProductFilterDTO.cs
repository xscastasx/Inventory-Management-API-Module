namespace InventoryManagement.API.Models
{
    public class ProductFilterDTO //DTO for getting the filters for a quuery
    {
        public string? Name { get; set; }
        public int? CategoryId { get; set; }
        public int? MaxStock { get; set; }
        public int? MinStock { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Search {  get; set; }

    }
}
