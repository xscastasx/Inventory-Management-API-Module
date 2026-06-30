using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces.Products
{
    public interface IProductUpdater
    {
        Task<Product> ApplyUpdateAsync(Product product, ProductUpdateDTO dTO);
    }
}
