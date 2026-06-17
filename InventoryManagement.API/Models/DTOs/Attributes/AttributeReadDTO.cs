using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Models.DTOs.Attributes
{
    public class AttributeReadDTO //DTO for Reading an attribute
    {
        public int AttributeDefinitionId { get; set; } //Foreing key that links the defintion of an attribute to an attribute
        public string Name { get; set; } = string.Empty;
        public string DataType { get; set; }

        //The following properties are nullable as they are intended for searching purposes

        public string? ValueString { get; set; }
        public decimal? ValueNumber { get; set; }
        public bool? ValueBoolean { get; set; }
        public DateTime? ValueDate { get; set; }
    }
}
