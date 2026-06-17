using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Models.DTOs.Attributes
{
    public class AttributeDefinitionCreateDTO //DTO for Creating the defintion of an attribute
    {
        public string Name { get; set; }
        public string DataType { get; set; } // "text", "number", "yesno", "date", "decimal"
        public bool IsRequired { get; set; }
        public int ProductTypeId { get; set; } //Foreing key that links attributes to a ProductType
    }

}
