using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces.AttributeDefinitions
{
    public interface IAttributeDefinitionService
    {
        #region Methods
        Task<Result<AttributeDefinitionReadDTO?>> CreateAsync(AttributeDefinitionCreateDTO dto);
        Task<Result<List<AttributeDefinitionReadDTO?>>> GetAllAsync(); 
        Task<Result<AttributeDefinitionReadDTO?>> GetByIdAsync(int id); 
        Task<Result<List<AttributeDefinitionReadDTO>>> GetByProductTypeAsync(int productTypeId); 
        Task<Result<AttributeDefinitionReadDTO?>> UpdateAsync(int id, AttributeDefinitionUpdateDTO dto); 
        Task<Result<bool>> DeleteAsync(int id);
        #endregion
    }
}
