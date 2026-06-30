using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces.AttributeDefinitions
{
    public interface IAttributeDefinitionService
    {
        Task<ApiResponse<AttributeDefinitionReadDTO?>> CreateAsync(AttributeDefinitionCreateDTO dto); //Abstract method for creating an AtrributeDefiniiton
        Task<ApiResponse<AttributeDefinitionReadDTO?>> GetByIdAsync(int id); //Abstract method for reading an AttributeDefinition by it's Id
        Task<ApiResponse<List<AttributeDefinitionReadDTO>>> GetByProductTypeAsync(int productTypeId); //Abstract method for reading all AttributeDefinitionsn assigned to a ProductType
        Task<ApiResponse<AttributeDefinitionReadDTO?>> UpdateAsync(int id, AttributeDefinitionUpdateDTO dto); //Abstract method ofr updating an AttributeDefinition
        Task<ApiResponse<bool>> DeleteAsync(int id); //Abstract method for deleting an AttributeDefinition
    }
}
