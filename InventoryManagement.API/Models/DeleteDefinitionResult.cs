namespace InventoryManagement.API.Models
{
    /// <summary>
    /// Enum for letting the system know deletion is allowed
    /// </summary>
    public enum DeleteDefinitionResult
    {
        CanDelete,
        IsSystem,
        HasAssignedValues
    }
}
