namespace InventoryManagement.API.Domain
{
    public class ProductType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<ProductAttributeDefinition> AttributeDefinitions { get; set; } = new();
        public List<Product> Products { get; set; } = new();
    }
}
