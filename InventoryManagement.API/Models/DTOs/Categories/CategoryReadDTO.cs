namespace InventoryManagement.API.Models
{
    /// <summary>
    /// DTO used when Reading a Category
    /// </summary>
    public class CategoryReadDTO
    {
        #region Properties
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        #endregion
    }
}
