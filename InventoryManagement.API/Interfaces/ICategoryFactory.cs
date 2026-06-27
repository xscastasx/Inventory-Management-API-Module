using InventoryManagement.API.Models;

namespace InventoryManagement.API.Interfaces
{
    public interface ICategoryFactory
    {
        Category Create(CategoryCreateDTO dto);
    }
}
