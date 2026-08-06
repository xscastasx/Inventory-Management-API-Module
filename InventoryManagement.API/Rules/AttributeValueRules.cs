using InventoryManagement.API.Configuration;
using InventoryManagement.API.Exceptions;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeValues;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Rules
{
    public class AttributeValueRules : IAttributeValueRules
    {
        private readonly AppDbContext _db;
        private readonly IMessageCatalog _message;

        public AttributeValueRules(AppDbContext db, IMessageCatalog messageCatalog)
        {
            _db = db;
            _message = messageCatalog;
        }
    }
}
