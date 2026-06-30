using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces.ProductTypes
{
    public interface IProductTypeFactory
    {
        ProductType Create(ProductTypeCreateDTO dTO); //Abstract method for Creating a ProductType
    }
}
