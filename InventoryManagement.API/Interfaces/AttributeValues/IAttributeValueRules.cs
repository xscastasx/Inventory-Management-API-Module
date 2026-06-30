using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces.AttributeValues
{
    public interface IAttributeValueRules
    {
        Task<ValidationResult> ValidateValuesCreationAsync(Product product, List<AttributeValueDTO> dtos);
    }
}
