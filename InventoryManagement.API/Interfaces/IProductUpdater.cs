using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces
{
    public interface IProductUpdater
    {
        Task<Product> ApplyUpdateAsync(Product product, ProductUpdateDTO dTO);
    }
}
