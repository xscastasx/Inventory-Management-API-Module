using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.ProductType;

namespace InventoryManagement.API.Interfaces.ProductTypes
{
    public interface IProductTypeService
    {
        Task<Result<ProductTypeReadDTO?>> CreateProductTypeAsync(ProductTypeCreateDTO dto); //Abstract method for creating a ProductType
        Task<Result<List<ProductTypeReadDTO>>> GetAllProductTypesAsync(); //Abstract method for reading all ProductTypes
        Task<Result<ProductTypeReadDTO?>> GetProductTypeByIdAsync(int id); //Abstract method for reading a ProductType by Id
        Task<Result<ProductTypeReadDTO?>> UpdateProductTypeAsync(int id, ProductTypeUpdateDTO dto); //Abstract method for updating a ProductType
        Task<Result<bool>> DeleteProductTypeAsync(int id); //Abstract method for deleting a ProductType
    }

}
