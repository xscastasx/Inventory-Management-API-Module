using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Interfaces.Categories
{
    public interface ICategoryRules
    {
        Task<bool> CanDeleteAsync(int id); //Abstract Task for validating that a Category can be deleted
        Task<ValidationResult> ValidateCategoryForCreationAsync(CategoryCreateDTO dTO);
        Task<bool> CategoryNameExistsAsync(string name);
        Task<bool> CategoryExistsAsync(int categoryId);
    }
}
