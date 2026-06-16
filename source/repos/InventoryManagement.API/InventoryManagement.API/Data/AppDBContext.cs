using InventoryManagement.API.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Data
{
    public class AppDbContext : DbContext //Setting up the database
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<ProductAttributeDefinition> ProductAttributeDefinitions { get; set; }
        public DbSet<ProductAttributeValue> ProductAttributeValues { get; set; }




    }
}
