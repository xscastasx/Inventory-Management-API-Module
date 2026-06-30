namespace InventoryManagement.API.Interfaces.Categories;
    public interface ICategoryRules
    {
        Task<bool> CanDeleteAsync(int id); //Abstract Task for validating that a Category can be deleted
    }

