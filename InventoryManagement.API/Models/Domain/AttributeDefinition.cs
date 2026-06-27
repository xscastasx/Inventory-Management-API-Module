namespace InventoryManagement.API.Models.Domain
{
    public class AttributeDefinition
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public AttributeDataType DataType { get; set; }
        public bool IsSystem { get; set; }
        public bool IsEditable { get; set; }
        public bool IsRequired { get; set; }

        public List<string>? Options { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public string? Unit { get; set; }

        public int ProductTypeId { get; set; }
        public ProductType ProductType { get; set; }
    }

}
