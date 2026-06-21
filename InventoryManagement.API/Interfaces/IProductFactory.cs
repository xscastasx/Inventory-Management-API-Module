using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces
{
    public interface IProductFactory
    {
        Task<Product> CreateAsync(ProductCreateDTO dto);
    }

}
