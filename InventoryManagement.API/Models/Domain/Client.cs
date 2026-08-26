namespace InventoryManagement.API.Models.Domain
{
    /// <summary>
    /// Class that defines the Client model, (tenant)
    /// </summary>
    public class Client
    {
        #region Properties
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        #endregion
    }
}
