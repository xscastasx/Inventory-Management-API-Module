using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Categories;

namespace InventoryManagement.API.Interfaces.Categories
{
    public interface ICategoryUpdater 
    {
        Task<Result<Category>> ApplyUpdatesAsync(Category entity, CategoryUpdateDTO dto);
    }
}
