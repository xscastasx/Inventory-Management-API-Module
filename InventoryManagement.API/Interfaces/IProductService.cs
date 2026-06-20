using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces
{
    public interface IProductService
    {
        Task<ProductCreationResult> CreateProductAsync(ProductCreateDTO dto);
        Task<List<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<PagedResponse<Product>> GetProductsAsync(ProductQueryDTO dto);
        Task<Product?> UpdateProductAsync(int id, ProductUpdateDTO dto);
        Task<bool> DeleteProductAsync(int id);
        Task<bool> SetAttributeValueAsync(int productId, int definitionId, string value);
        Task<List<Product>> SearchProductsAsync(string query);
    }

}
