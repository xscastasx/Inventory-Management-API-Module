using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.API.Configuration
{
    public class ProductTypeConfig : IEntityTypeConfiguration<ProductType>
    {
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
    }

}
