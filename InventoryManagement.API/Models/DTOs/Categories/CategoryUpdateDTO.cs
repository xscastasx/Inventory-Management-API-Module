using InventoryManagement.API.Interfaces;

namespace InventoryManagement.API.Models.DTOs.Categories
{
    /// <summary>
    /// DTO used when Updating a Category
    /// </summary>
    public class CategoryUpdateDTO : IHasNameUpdate
    {
        #region Properties
        public string? Name { get; set; }
        #endregion
    }
}
