namespace InventoryManagement.API.Interfaces
{
    /// <summary>
    /// Interface that allows the BaseService to know what Entities have Ids
    /// </summary>
    public interface IHasId
    {
        #region Properties 
        public int Id { get; set; }
        #endregion 
    }
}
