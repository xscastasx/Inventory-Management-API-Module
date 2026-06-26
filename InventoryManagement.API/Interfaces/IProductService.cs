using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces
{
    public interface IProductService
    {
        Task<ApiResponse<ProductReadDTO>> CreateProductAsync(ProductCreateDTO dto);
        Task<List<Product>> GetAllProductsAsync();
        Task<ProductReadDTO?> GetProductByIdAsync(int id);
        Task<PagedResponse<ProductReadDTO>> GetProductsAsync(ProductQueryDTO dto);
        Task<ProductReadDTO?> UpdateProductAsync(int id, ProductUpdateDTO dto);
        Task<bool> DeleteProductAsync(int id);
        //Task<bool> SetAttributeValueAsync(int productId, int definitionId, string value);
        Task<List<ProductReadDTO>> SearchProductsAsync(string query);
    }

}
