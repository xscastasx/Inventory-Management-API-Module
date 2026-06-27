using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.ProductType;

namespace InventoryManagement.API.Interfaces
{
    public interface IProductTypeService
    {
        Task<ApiResponse<ProductTypeReadDTO?>> CreateProductTypeAsync(ProductTypeCreateDTO dto);
        Task<ApiResponse<List<ProductTypeReadDTO>>> GetAllProductTypesAsync();
        Task<ApiResponse<ProductTypeReadDTO?>> GetProductTypeByIdAsync(int id);
        Task<ApiResponse<ProductTypeReadDTO?>> UpdateProductTypeAsync(int id, ProductTypeUpdateDTO dto);
        Task<ApiResponse<bool>> DeleteProductTypeAsync(int id);
    }

}
