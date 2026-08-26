namespace InventoryManagement.API.Models
{
    /// <summary>
    /// DTO used when Creating a Category
    /// </summary>
    public class CategoryCreateDTO
    {
        #region Properties
        public string Name { get; set; } = string.Empty;
        #endregion
    }
}
