using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.ProductType;

namespace InventoryManagement.API.Interfaces.Products
{
    public interface IProductUpdater
    {
        Task<Result<Product>> ApplyUpdatesAsync(Product entity, ProductUpdateDTO dto);
    }
}
