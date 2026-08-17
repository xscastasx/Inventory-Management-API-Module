using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces.Auth
{
    public interface ITenantContext
    {
        Guid ClientId { get; }
        ApplicationUser CurrentUser { get; }
    }
}
