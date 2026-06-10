namespace InventoryManagement.API.Domain
{
    public class ProductAttributeValue
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int AttributeDefinitionId { get; set; }
        public ProductAttributeDefinition? AttributeDefinition { get; set; }

        public string? ValueString { get; set; }
        public decimal? ValueNumber { get; set; }
        public bool? ValueBoolean { get; set; }
        public DateTime? ValueDate { get; set; }
    }
}
