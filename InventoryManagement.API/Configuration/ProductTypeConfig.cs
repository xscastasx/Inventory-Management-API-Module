using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.API.Configuration
{
    /// <summary>
    /// Sets-up the Database table for Product Type
    /// </summary>
    public class ProductTypeConfig : IEntityTypeConfiguration<ProductType>
    {
        #region Methods
        /// <summary>
        /// Configures the Product Type table
        /// </summary>
        /// <param name="builder"></param>
        public void Configure(EntityTypeBuilder<ProductType> builder)
        {
            builder.ToTable("ProductType");

            builder.HasKey(pt => pt.Id);

            builder.Property(pt => pt.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasOne(pt => pt.Category)
                   .WithMany(c => c.ProductTypes)
                   .HasForeignKey(pt => pt.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
        #endregion
    }
}
