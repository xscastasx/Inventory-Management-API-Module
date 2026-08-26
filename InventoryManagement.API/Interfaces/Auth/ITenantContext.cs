using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces.Auth
{
    /// <summary>
    /// Interface for implementing Tenant Context (HttpContext for the current user)
    /// </summary>
    public interface ITenantContext
    {
        #region Properties
        Guid ClientId { get; }
        ApplicationUser CurrentUser { get; }
        #endregion
    }
}
