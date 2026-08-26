using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;

namespace InventoryManagement.API.Interfaces.AttributeDefinitions
{
    public interface IAttributeDefinitionFactory
    {
        #region Methods
        AttributeDefinition Create(AttributeDefinitionCreateDTO dto);
        AttributeDefinition CreateSystemDefinition(int productTypeId);
        #endregion
    }
}
