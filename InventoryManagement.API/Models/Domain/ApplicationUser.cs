using Microsoft.AspNetCore.Identity;

namespace InventoryManagement.API.Models.Domain
{
    /// <summary>
    /// Custom Application User inherits from IdentityUser
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        #region Properties
        public Guid ClientId { get; set; }
        public string? DisplayName { get; set; }
        public DateTime CreatedAt { get; set; }
        #endregion
    }
}
