using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces
{
    public interface IProductService
    {
        Task<ApiResponse<ProductReadDTO>> CreateProductAsync(ProductCreateDTO dto);
        Task<ApiResponse<ProductReadDTO?>> GetProductByIdAsync(int id);
        Task<ApiResponse<PagedResponse<ProductReadDTO>>> GetProductsAsync(ProductQueryDTO dto);
        Task<ApiResponse<ProductReadDTO?>> UpdateProductAsync(int id, ProductUpdateDTO dto);
        Task<bool> DeleteProductAsync(int id);
        //Task<bool> SetAttributeValueAsync(int productId, int definitionId, string value);
        Task<ApiResponse<List<ProductReadDTO>>> SearchProductsAsync(string query);
    }

}
