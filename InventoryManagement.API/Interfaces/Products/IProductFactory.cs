using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces.Products
{
    public interface IProductFactory
    {
        Task<Product> CreateAsync(ProductCreateDTO dto);
    }

}
