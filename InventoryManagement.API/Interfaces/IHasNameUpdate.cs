namespace InventoryManagement.API.Interfaces
{
    /// <summary>
    /// Interface that allows the BaseUpdater to know if a Name has been updated
    /// </summary>
    public interface IHasNameUpdate
    {
        #region Properties
        string? Name { get; }
        #endregion
    }
}
