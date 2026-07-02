using InventoryManagement.API.Interfaces;

namespace InventoryManagement.API.Models.DTOs.ProductType
{
    public class ProductTypeUpdateDTO : IHasNameUpdate //DTO for Updating the name of a Product Type
    {
        public string? Name { get; set; }
    }
}
