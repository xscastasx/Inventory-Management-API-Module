namespace InventoryManagement.API.Interfaces
{
    public interface IProductTypeRules
    {
        Task<bool> CanDeleteAsync(int id);
    }
}
