namespace InventoryManagement.API.Interfaces
{
    /// <summary>
    /// Interface that allows the different services and factories to know about the tenant 
    /// corresponding to a specific domain object
    /// </summary>
    public interface ITenantOwned
    {
        #region Properties
        Guid ClientId { get; set; }
        #endregion
    }
}
