namespace InventoryManagement.API.Domain
{
    public class ProductType
    {
        public int Id { get; set; } //Primary Key
        public string Name { get; set; } = string.Empty; //Required and Unique

        public List<ProductAttributeDefinition> AttributeDefinitions { get; set; } = new(); 
        public List<Product> Products { get; set; } = new();
    }
}
