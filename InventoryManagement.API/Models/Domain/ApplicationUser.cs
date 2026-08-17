using Microsoft.AspNetCore.Identity;

namespace InventoryManagement.API.Models.Domain
{
    public class ApplicationUser : IdentityUser
    {
        public Guid ClientId { get; set; }
        public string? DisplayName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
