using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.ProductType;

namespace InventoryManagement.API.Interfaces.ProductTypes
{
    public interface IProductTypeFactory
    {
        ProductType Create(ProductTypeCreateDTO dTO); //Abstract method for Creating a ProductType
    }
}
