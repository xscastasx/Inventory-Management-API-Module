using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace InventoryManagement.API.Configuration
{
    /// <summary>
    /// Factory to help the builder when building the UsersDbContext
    /// </summary>
    public class UsersDbContextFactory : IDesignTimeDbContextFactory<UsersDbContext>
    {
        #region Methods
        /// <summary>
        /// Method for creating the DbContext for the UsersDb
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public UsersDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<UsersDbContext>();

            optionsBuilder.UseNpgsql(
                "Host=localhost;Port=5432;Database=clients;Username=postgres;Password=postgres"
            );

            return new UsersDbContext(optionsBuilder.Options);
        }
        #endregion
    }
}
