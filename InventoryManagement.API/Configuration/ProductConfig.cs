using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.API.Configuration
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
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
    }

}
