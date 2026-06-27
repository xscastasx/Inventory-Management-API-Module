namespace InventoryManagement.API.Interfaces
{
    public interface ICategoryRules
    {
        Task<bool> CanDeleteAsync(int id);
    }
}
