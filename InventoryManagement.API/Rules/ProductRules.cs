using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Rules
{
    public class ProductRules : IProductRules
    {
        public Task<bool> CanDelete(Product product)
        {
            return Task.FromResult(true);
        }
    }

}
