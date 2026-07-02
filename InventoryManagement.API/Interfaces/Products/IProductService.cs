using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces.Products
{
    public interface IProductService
    {
        Task<Result<ProductReadDTO>> CreateProductAsync(ProductCreateDTO dto);
        Task<Result<ProductReadDTO?>> GetProductByIdAsync(int id);
        //Task<Result<PagedResponse<ProductReadDTO>>> GetProductsAsync(ProductQueryDTO dto);
        Task<Result<List<ProductReadDTO>>> GetAllProductAsync();
        Task<Result<ProductReadDTO?>> UpdateProductAsync(int id, ProductUpdateDTO dto);
        Task<Result<bool>> DeleteProductAsync(int id);
        //Task<Result<List<ProductReadDTO>>> SearchProductsAsync(string query);
    }

}
