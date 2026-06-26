namespace InventoryManagement.API.Models
{
    public class ProductFilterDTO //DTO for getting the filters for a quuery
    {
        public string? Name { get; set; }
        public int? CategoryId { get; set; }
        public int? ProductTypeId { get; set; }
        public string? Search {  get; set; }

    }
}
