namespace InventoryManagement.API.Interfaces
{
    public interface IEntityWithName
    {
        int Id { get; }
        string Name { get; set; }
    }
}
