using InventoryManagement.API.Domain;


namespace InventoryManagement.API.Models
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
