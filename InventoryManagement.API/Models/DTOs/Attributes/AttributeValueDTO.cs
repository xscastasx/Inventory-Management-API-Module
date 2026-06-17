using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Models.DTOs.Attributes
{
    public class AttributeValueDTO //DTO that contains data for the value of an attribute
    {
        public int AttributeDefinitionId { get; set; } //Foreing key that links an attribute definition to a value

        public string Value { get; set; } //The actual value of the attribute
    }
}
