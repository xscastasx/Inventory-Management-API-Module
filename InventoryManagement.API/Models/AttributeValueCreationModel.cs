using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Models
{
    public class AttributeValuesCreationModel
    {
        public Product Product { get; init; }
        public List<AttributeValueDTO> Dtos { get; init; }
    }

}
