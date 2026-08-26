using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Models
{
    /// <summary>
    /// DTO used when Creating a Product
    /// </summary>
    public class ProductCreateDTO
    {
        #region Properties
        public required string Name { get; set; }
        public required int InitialStock { get; set; }
        public int ProductTypeId { get; set; } //Foreing key for ProductType
        public List<AttributeValueDTO> Attributes { get; set; } = new(); //Contains the values of the attributes 
        #endregion

    }
}
