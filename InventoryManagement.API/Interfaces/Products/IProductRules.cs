using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces.Products
{
    public interface IProductRules
    {
        Task<bool> CanDeleteAsync(int id);
        Task<ValidationResult> ValidateProductForCreationAsync(ProductCreateDTO dto);
        Task<bool> ProductNameExistsAsync(string name);
    }
}
