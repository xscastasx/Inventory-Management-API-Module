using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces.AttributeDefinitions
{
    public interface IAttributeDefinitionRules
    {
        Task<bool> AttributeNameExistsAsync(int productTypeId, string name, int? excludeId = null); //Abstract rule 
        Task<DeleteDefinitionResult> CanDeleteAsync(int definitionId);
    }
}
