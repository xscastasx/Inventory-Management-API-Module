namespace InventoryManagement.API.Interfaces
{
    /// <summary>
    /// Interface for allowing the BaseUpdater to know what Entity has a Name that can be updated
    /// </summary>
    public interface IEntityWithName
    {
        #region Properties
        int Id { get; }
        string Name { get; set; }
        #endregion
    }
}
