namespace InventoryManagement.API.Models.DTOs.Search
{
    /// <summary>
    /// DTO for transferring the Query to the Service
    /// </summary>
    public class SearchQueryDTO
    {
        #region Properties
        public string Search { get; set; }

        public PaginationDTO Pagination { get; set; }
        public SearchSortDTO Sort { get; set; }

        public bool IncludeCategories { get; set; } = true;
        public bool IncludeProductTypes { get; set; } = true;
        public bool IncludeAttributeDefinitions { get; set; } = true;
        public bool IncludeProducts { get; set; } = true;
        public bool IncludeAttributeValues { get; set; } = true;
        #endregion
    }
}
