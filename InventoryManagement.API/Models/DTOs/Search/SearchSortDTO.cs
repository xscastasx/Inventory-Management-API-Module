namespace InventoryManagement.API.Models.DTOs.Search
{
    /// <summary>
    /// DTO for Sorting the query
    /// </summary>
    public class SearchSortDTO
    {
        #region Properties
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; } //If false then sorts ascending
        #endregion
    }
}
