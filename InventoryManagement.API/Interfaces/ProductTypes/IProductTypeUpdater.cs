using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.ProductType;

namespace InventoryManagement.API.Interfaces.ProductTypes
{
    public interface IProductTypeUpdater
    {
        Task<Result<ProductType>> ApplyUpdatesAsync(ProductType entity, ProductTypeUpdateDTO dto);
    }
}
