using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.API.Configuration
{
    /// <summary>
    /// Set-up the Attribute Definition tables
    /// </summary>
    public class AttributeDefinitionConfiguration : IEntityTypeConfiguration<AttributeDefinition>
    {
        #region Methods
        /// <summary>
        /// Configures the Attribute Definition table
        /// </summary>
        /// <param name="builder"></param>
        public void Configure(EntityTypeBuilder<AttributeDefinition> builder)
        {
            builder.ToTable("AttributeDefinitions");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            //Store enum as string in the database
            builder.Property(a => a.DataType)
                   .HasConversion<string>()
                   .IsRequired();

            // Relationship: AttributeDefinition belongs to ProductType
            builder.HasOne(a => a.ProductType)
                   .WithMany(pt => pt.AttributeDefinitions)
                   .HasForeignKey(a => a.ProductTypeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
        #endregion 
    } 
}
