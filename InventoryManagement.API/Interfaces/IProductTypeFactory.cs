using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces
{
    public interface IProductTypeFactory
    {
        ProductType Create(ProductTypeCreateDTO dTO);
    }
}
