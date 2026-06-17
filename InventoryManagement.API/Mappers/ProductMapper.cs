using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;


namespace InventoryManagement.API.Mappers
{
    public static class ProductMapper
    {
        public static ProductReadDTO ToReadDTO(Product p)
        {
            return new ProductReadDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                
                CategoryName = p.Category?.Name ?? ""
            };
        }

    }
}
