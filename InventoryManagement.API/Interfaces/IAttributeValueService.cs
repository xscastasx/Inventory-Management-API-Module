using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces
{
    public interface IAttributeValueService
    {
        Task<List<AttributeValue>> CreateAttributeValuesAsync(Product product, List<AttributeValueDTO> dtos);
        Task<List<AttributeValue>> UpdateAttributeValuesAsync(Product product, List<AttributeValueDTO> dtos);
    }
}
