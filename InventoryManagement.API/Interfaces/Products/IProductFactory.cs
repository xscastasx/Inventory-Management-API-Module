using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces.Products
{
    public interface IProductFactory
    {
        Task<Result<Product>> CreateAsync(ProductCreateDTO dto);
    }

}
