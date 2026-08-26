using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using InventoryManagement.API.Models.DTOs.Categories;

namespace InventoryManagement.API.Interfaces.AttributeDefinitions
{
    public interface IAttributeDefinitionUpdater
    {
        #region Methods 
        Task<Result<AttributeDefinition>> ApplyUpdatesAsync(AttributeDefinition entity, AttributeDefinitionUpdateDTO dto);
        #endregion 
    }
}
