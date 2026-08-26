using InventoryManagement.API.Models;

namespace InventoryManagement.API.Mappers
{
    /// <summary>
    /// Maps a Category to ReadDTO
    /// </summary>
    public static class CategoryMapper
    {
        /// <summary>
        /// Method for mapping a Category to a CategoryReadDTO
        /// </summary>
        /// <param name="c"></param>
        /// <returns>A CategoryReadDTO</returns>
        public static CategoryReadDTO ToReadDTO (Category c) 
        {
            return new CategoryReadDTO
            {
                Id = c.Id,
                Name = c.Name,
            };
        }
    }
}
