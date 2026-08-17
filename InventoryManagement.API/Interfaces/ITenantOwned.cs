namespace InventoryManagement.API.Interfaces
{
    public interface ITenantOwned
    {
        Guid ClientId { get; }
    }
}
