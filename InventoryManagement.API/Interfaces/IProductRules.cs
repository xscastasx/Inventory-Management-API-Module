using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces
{
    public interface IProductRules
    {
        Task<bool> CanDeleteAsync(int id);
    }
}
