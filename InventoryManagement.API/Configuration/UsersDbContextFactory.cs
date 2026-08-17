using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace InventoryManagement.API.Configuration
{
    public class UsersDbContextFactory : IDesignTimeDbContextFactory<UsersDbContext>
    {
        public UsersDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<UsersDbContext>();

            optionsBuilder.UseNpgsql(
                "Host=localhost;Port=5432;Database=clients;Username=postgres;Password=postgres"
            );

            return new UsersDbContext(optionsBuilder.Options);
        }
    }
}
