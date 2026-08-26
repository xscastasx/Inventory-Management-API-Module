namespace InventoryManagement.API.Models
{
    /// <summary>
    /// Enum for the diffenrent Error types
    /// </summary>
    public enum ErrorType
    {
        Validation,
        NotFound,
        Conflict,
        BusinessRule,
        Unauthorized
    }
}
