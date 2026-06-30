namespace InventoryManagement.API.Models.Domain
{
    public enum DeleteDefinitionResult
    {
        CanDelete,
        IsSystem,
        HasAssignedValues
    }
}
