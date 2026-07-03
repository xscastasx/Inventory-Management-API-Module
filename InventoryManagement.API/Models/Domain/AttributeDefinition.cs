using InventoryManagement.API.Interfaces;

namespace InventoryManagement.API.Models.Domain
{
    public class AttributeDefinition : IEntityWithName, IHasId
    {
        public int Id { get; set; }
        public string Name { get; internal set; } = string.Empty; //Name is required

        string IEntityWithName.Name
        {
            get => Name;
            set => Name = value;
        }
        public AttributeDataType DataType { get; set; } //Enum 
        public bool IsSystem { get; set; } //For System-Defined Attributes
        public bool IsEditable { get; set; } 
        public bool IsRequired { get; set; } //Whether the attribute must have a value assigned always at Product creation

        public List<string>? Options { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public string? Unit { get; set; }

        public int ProductTypeId { get; set; } //Foreign key to a ProductTypeId
        public ProductType? ProductType { get; set; } //An Attribute Definition belongs to a Product Type
    }

}
