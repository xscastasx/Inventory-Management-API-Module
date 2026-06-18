using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.API.Configuration
{
    public class AttributeDefinitionConfiguration : IEntityTypeConfiguration<AttributeDefinition>
    {
        public void Configure(EntityTypeBuilder<AttributeDefinition> builder)
        {
            builder.ToTable("AttributeDefinitions");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            // ⭐ Store enum as string in the database
            builder.Property(a => a.DataType)
                   .HasConversion<string>()
                   .IsRequired();

            // Optional fields
            builder.Property(a => a.Unit)
                   .HasMaxLength(20);

            // Options stored as JSON (recommended)
            builder.Property(a => a.Options)
                   .HasColumnType("jsonb"); // PostgreSQL example
                                            // For SQL Server use: .HasConversion(...)

            // Relationship: AttributeDefinition belongs to ProductType
            builder.HasOne(a => a.ProductType)
                   .WithMany(pt => pt.AttributeDefinitions)
                   .HasForeignKey(a => a.ProductTypeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
