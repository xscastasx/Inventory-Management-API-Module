using InventoryManagement.API.Models;

namespace InventoryManagement.API.Interfaces.Categories
{
    public interface ICategoryFactory
    {
         Category Create(CategoryCreateDTO dto); //Abstract "Category" creation method
    }
}
