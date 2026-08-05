namespace InventoryManagement.API.Models.DTOs.Search
{
    public class PaginationDTO //DTO for transfering the settings for the desired pagination
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
