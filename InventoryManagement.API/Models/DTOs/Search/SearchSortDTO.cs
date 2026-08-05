namespace InventoryManagement.API.Models.DTOs.Search
{
    public class SearchSortDTO
    {
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; } //If false then sorts ascending
    }
}
