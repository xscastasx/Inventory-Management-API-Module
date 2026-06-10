namespace InventoryManagement.API.Domain
{
    public class ProductAttributeDefinition
    {
        public int Id { get; set; }

        public int ProductTypeId { get; set; }
        public ProductType? ProductType { get; set; }

        public string Name { get; set; } = string.Empty;

        public AttributeDataType DataType { get; set; }

        public bool IsRequired { get; set; }
    }
}
