using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.API.Configuration
{
    /// <summary>
    /// Set-up the Database Table for Category
    /// </summary>
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        #region Methods
        /// <summary>
        /// Configures the Category table
        /// </summary>
        /// <param name="builder"></param>
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Category");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasMany(c => c.ProductTypes)
                   .WithOne(pt => pt.Category)
                   .HasForeignKey(pt => pt.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
        #endregion
    }
}
