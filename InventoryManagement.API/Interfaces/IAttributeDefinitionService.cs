using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces
{
    public interface IAttributeDefinitionService
    {
        Task<AttributeDefinition?> CreateAsync(AttributeDefinitionCreateDTO dto);
        Task<AttributeDefinition?> GetByIdAsync(int id);
        Task<List<AttributeDefinition>> GetByProductTypeAsync(int productTypeId);
        Task<AttributeDefinition?> UpdateAsync(int id, AttributeDefinitionUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
