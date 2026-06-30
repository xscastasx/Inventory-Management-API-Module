using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces.ProductTypes
{
    public interface IProductTypeRules
    {
        Task<bool> CanDeleteAsync(int id); //Rule for allowing ProductType delete

        Task<bool> ProductTypeExistsAsync(int productTypeId);
        Task<bool> ProductTypeNameExistsAsync(string name);
        Task<bool> ProductTypeHasDefinitionsAsync(int id);
        Task<ValidationResult> ValidateProductTypeCreationAsync(ProductTypeCreateDTO dTO);
     }
}
