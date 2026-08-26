using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.API.Configuration
{
    /// <summary>
    /// Sets-up the Database table for Product
    /// </summary>
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        #region Methods
        /// <summary>
        /// Configures the Product table
        /// </summary>
        /// <param name="builder"></param>
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Product");

            builder.HasKey(p => p.Id);

            builder.HasOne(p => p.ProductType)
                   .WithMany(pt => pt.Products)
                   .HasForeignKey(p => p.ProductTypeId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
        }
        #endregion
    }
}
