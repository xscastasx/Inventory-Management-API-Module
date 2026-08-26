using InventoryManagement.API.Interfaces;

namespace InventoryManagement.API.Models.DTOs.ProductType
{
    /// <summary>
    /// DTO used when Updating a Product Type
    /// </summary>
    public class ProductTypeUpdateDTO : IHasNameUpdate
    {
        #region Properties
        public string? Name { get; set; }
        #endregion
    }
}
