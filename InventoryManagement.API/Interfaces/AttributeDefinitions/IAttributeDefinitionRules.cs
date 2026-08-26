using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces.AttributeDefinitions
{
    public interface IAttributeDefinitionRules
    {
        #region Methods
        Task<bool> AttributeNameExistsAsync(int productTypeId, string name, Guid tenantId, int? excludeId = null); //Abstract rule 
        Task<DeleteDefinitionResult> CanDeleteAsync(int definitionId);
        #endregion
    }
}
