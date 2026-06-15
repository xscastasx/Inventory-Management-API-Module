using InventoryManagement.API.Domain;

namespace InventoryManagement.API.Models
{
    public class AttributeDefinitionCreateDTO
    {
        public string Name { get; set; }
        public string DataType { get; set; } // "text", "number", "yesno", "date", "decimal"
        public bool IsRequired { get; set; }
        public int ProductTypeId { get; set; }
    }

}
