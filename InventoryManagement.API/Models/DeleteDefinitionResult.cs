namespace InventoryManagement.API.Models
{
    public enum DeleteDefinitionResult
    {
        CanDelete,
        IsSystem,
        HasAssignedValues
    }
}
