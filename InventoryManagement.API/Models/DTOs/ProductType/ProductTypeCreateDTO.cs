namespace InventoryManagement.API.Models.DTOs.ProductType
{
    /// <summary>
    /// DTO used when Creating a Product Type
    /// </summary>
    public class ProductTypeCreateDTO
    {
        #region Properties
        public string Name { get; set; } = string.Empty; 
        public int CategoryId { get; set; }
        #endregion
    }
}
