namespace InventoryManagement.API.Models.DTOs.Search
{
    public class SearchQueryDTO
    {
        public string Search { get; set; }

        public PaginationDTO Pagination { get; set; }
        public SearchSortDTO Sort { get; set; }

        public bool IncludeCategories { get; set; } = true;
        public bool IncludeProductTypes { get; set; } = true;
        public bool IncludeAttributeDefinitions { get; set; } = true;
        public bool IncludeProducts { get; set; } = true;
        public bool IncludeAttributeValues { get; set; } = true;
    }

}
