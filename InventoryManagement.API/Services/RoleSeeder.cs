using Microsoft.AspNetCore.Identity;

namespace InventoryManagement.API.Services
{
    /// <summary>
    /// Class for creating roles
    /// </summary>
    public static class RoleSeeder
    {
        #region Methods
        /// <summary>
        /// Method for creating Roles on startup
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles =
            {
            "SystemAdmin",
            "Admin",
            "Employee",
            "Buyer"
        };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
        #endregion
    }
}
