namespace InventoryManagement.API.Models.DTOs.Search
{
    /// <summary>
    /// DTO for transfering the settings for the desired pagination
    /// </summary>
    public class PaginationDTO 
    {
        #region Properties
        public int Page { get; set; } = 1; //Defaults to 1
        public int PageSize { get; set; } = 20; //Defaults to 20
        #endregion
    }
}
