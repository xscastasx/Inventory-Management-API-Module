using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces
{
    public interface IAttributeDefinitionService
    {
        Task<ApiResponse<AttributeDefinitionReadDTO?>> CreateAsync(AttributeDefinitionCreateDTO dto);
        Task<ApiResponse<AttributeDefinitionReadDTO?>> GetByIdAsync(int id);
        Task<ApiResponse<List<AttributeDefinitionReadDTO>>> GetByProductTypeAsync(int productTypeId);
        Task<ApiResponse<AttributeDefinitionReadDTO?>> UpdateAsync(int id, AttributeDefinitionUpdateDTO dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}
