namespace InventoryManagement.API.Interfaces
{
    public interface IAttributeDefinitionRules
    {
        Task<bool> NameExistsAsync(string name, int productTypeId, int excludeId);
        Task<bool> HasAssignedValuesAsync(int attributeDefinitionId);
    }
}
