using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AttributeValueConfiguration : IEntityTypeConfiguration<AttributeValue>
{
    public void Configure(EntityTypeBuilder<AttributeValue> builder)
    {
        builder.Property(av => av.Value)
            .HasColumnType("text")
            .IsRequired(false);

        builder.Property(av => av.ValueNumber)
            .HasColumnType("decimal(18,2)")
            .IsRequired(false);

        builder.Property(av => av.ValueBoolean)
            .HasColumnType("boolean")
            .IsRequired(false);

        builder.Property(av => av.ValueDate)
            .HasColumnType("timestamp")
            .IsRequired(false);
    }
}
