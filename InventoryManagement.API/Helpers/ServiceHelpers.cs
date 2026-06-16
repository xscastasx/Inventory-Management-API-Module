using InventoryManagement.API.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Helpers
{
    public class ServiceHelpers
    {
        private readonly AppDbContext _db;

        public ServiceHelpers(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> CategoryExistsAsync(int id)
        {
            return await _db.Categories.AnyAsync(c => c.Id == id);
        }

        public async Task<bool> ProductTypeExistsAsync(int id)
        {
            return await _db.ProductTypes.AnyAsync(t  => t.Id == id);
        }

    }
}
