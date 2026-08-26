using InventoryManagement.API.Models;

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
    }

}
