using InventoryManagement.API.Models.DTOs.Search;

namespace InventoryManagement.API.Models
{
    public class ProductQueryDTO //DTO that contains the other 3 DTOs for a fully fledged search + sorting
    {
        public ProductFilterDTO Filter { get; set; } = new(); //This is the filter
        public ProductSortDTO Sort { get; set; } = new(); //This is the sorting
        public PaginationDTO Pagination { get; set; } = new(); //This adds pagination
    }

}
