namespace InventoryManagement.API.Models.Domain
{
    public class AttributeDefinition
    {
        public int Id { get; set; } //Primary Key

        public int ProductTypeId { get; set; } //Foreing Key
        public ProductType ProductType { get; set; }

        public string Name { get; set; } //Required 

        public string DataType { get; set; } //Required

        public bool IsRequired { get; set; } //Required
        public DateTime CreatedAt { get; set; }

        public List<AttributeValue> AttributeValues { get; set; } = new();

    }
}
