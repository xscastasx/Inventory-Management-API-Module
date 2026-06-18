using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.ProductType;

namespace InventoryManagement.API.Interfaces
{
    public interface IProductTypeService
    {
        Task<ProductType?> CreateProductTypeAsync(ProductTypeCreateDTO dto);
        Task<List<ProductType>> GetAllProductTypesAsync();
        Task<ProductType?> GetProductTypeByIdAsync(int id);
        Task<ProductType?> UpdateProductTypeAsync(int id, ProductTypeUpdateDTO dto);
        Task<bool> DeleteProductTypeAsync(int id);
    }

}
