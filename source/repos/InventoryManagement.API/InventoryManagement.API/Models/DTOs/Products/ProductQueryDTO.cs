namespace InventoryManagement.API.Models
{
    public class ProductQueryDTO
    {
        public ProductFilterDTO Filter { get; set; } = new();
        public ProductSortDTO Sort { get; set; } = new();
        public PaginationDTO Pagination { get; set; } = new();
    }

}
