using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces.AttributeDefinitions
{
    public interface IAttributeDefinitionService
    {
        Task<Result<AttributeDefinitionReadDTO?>> CreateAsync(AttributeDefinitionCreateDTO dto); //Abstract method for creating an AtrributeDefiniiton
        Task<Result<List<AttributeDefinitionReadDTO?>>> GetAllAsync(); //Reads all
        Task<Result<AttributeDefinitionReadDTO?>> GetByIdAsync(int id); //Abstract method for reading an AttributeDefinition by it's Id
        Task<Result<List<AttributeDefinitionReadDTO>>> GetByProductTypeAsync(int productTypeId); //Abstract method for reading all AttributeDefinitionsn assigned to a ProductType
        Task<Result<AttributeDefinitionReadDTO?>> UpdateAsync(int id, AttributeDefinitionUpdateDTO dto); //Abstract method ofr updating an AttributeDefinition
        Task<Result<bool>> DeleteAsync(int id); //Abstract method for deleting an AttributeDefinition
    }
}
