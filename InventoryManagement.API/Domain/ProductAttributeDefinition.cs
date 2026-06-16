namespace InventoryManagement.API.Domain
{
    public class ProductAttributeDefinition
    {
        public int Id { get; set; } //Primary Key

        public int ProductTypeId { get; set; } //Foreing Key
        public ProductType ProductType { get; set; }

        public string Name { get; set; } //Required 

        public string DataType { get; set; } //Required

        public bool IsRequired { get; set; } //Required
    }
}
