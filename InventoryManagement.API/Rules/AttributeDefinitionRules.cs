using InventoryManagement.API.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Rules
{
    public class AttributeDefinitionRules
    {
        private readonly AppDbContext _db;

        public AttributeDefinitionRules(AppDbContext db)
        {
            _db = db;
        }
        public async Task<bool> NameExistsAsync(string name, int productTypeId, int excludeId)
        {
            return await _db.AttributeDefinitions.AnyAsync(d => d.ProductTypeId == productTypeId &&
                               d.Name == name &&
                               d.Id != excludeId);
        }

    }
}
