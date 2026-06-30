using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces.Products
{
    public interface IProductService
    {
        Task<ApiResponse<ProductReadDTO>> CreateProductAsync(ProductCreateDTO dto);
        Task<ApiResponse<ProductReadDTO?>> GetProductByIdAsync(int id);
        Task<ApiResponse<PagedResponse<ProductReadDTO>>> GetProductsAsync(ProductQueryDTO dto);
        Task<ApiResponse<ProductReadDTO?>> UpdateProductAsync(int id, ProductUpdateDTO dto);
        Task<ApiResponse<bool>> DeleteProductAsync(int id);
        Task<ApiResponse<List<ProductReadDTO>>> SearchProductsAsync(string query);
    }

}
