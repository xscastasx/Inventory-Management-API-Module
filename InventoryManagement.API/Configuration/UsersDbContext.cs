using InventoryManagement.API.Models.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Configuration
{
    /// <summary>
    /// Set-up the Users Database 
    /// </summary>
    public class UsersDbContext : IdentityDbContext<ApplicationUser>
    {
        #region Constructor 
        public UsersDbContext(DbContextOptions<UsersDbContext> options)
            : base(options) { }
        #endregion
        #region Properties
        public DbSet<Client> Clients { get; set; }
        #endregion
    }
}
