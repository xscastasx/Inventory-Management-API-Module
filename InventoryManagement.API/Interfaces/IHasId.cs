namespace InventoryManagement.API.Interfaces
{
    /// <summary>
    /// Interface that allows the BaseUpdater to know what objects have Id
    /// </summary>
    public interface IHasId
    {
        #region Properties 
        public int Id { get; set; }
        #endregion 
    }
}
