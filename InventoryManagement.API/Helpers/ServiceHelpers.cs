using InventoryManagement.API.Data;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Helpers
{
    public class ServiceHelpers
    {
        private readonly AppDbContext _db;
        private readonly IMessageCatalog _message;

        public ServiceHelpers(AppDbContext db, IMessageCatalog messageCatalog)
        {
            _db = db;
            _message = messageCatalog;
        }

        public async Task<bool> CategoryExistsAsync(int id) //Helper to validate the existence of a Category
        {
            return await _db.Categories.AnyAsync(c => c.Id == id);
        }

        public AttributeDataType MapToEnum(string type) //
        {
            return type.Trim().ToLower() switch
            {
                "text" => AttributeDataType.Text,
                "number" => AttributeDataType.Number,
                "decimal" => AttributeDataType.Decimal,
                "yesno" => AttributeDataType.Boolean,
                "boolean" => AttributeDataType.Boolean,
                "date" => AttributeDataType.Date,
                "dropdown" => AttributeDataType.Dropdown,
                _ => throw new ArgumentException($"Invalid attribute data type: {type}")
            };
        }
    }
}
