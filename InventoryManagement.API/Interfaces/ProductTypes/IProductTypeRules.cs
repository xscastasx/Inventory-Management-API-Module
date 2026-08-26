using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces.ProductTypes
{
    public interface IProductTypeRules
    {
        Task<bool> ProductTypeBelongsToTenantAsync(int productTypeId, Guid clientId);

        Task<bool> CanDeleteAsync(int id); //Rule for allowing ProductType delete

        Task<bool> ProductTypeExistsAsync(int productTypeId);
        Task<bool> ProductTypeHasDefinitionsAsync(int id);
    }
}
