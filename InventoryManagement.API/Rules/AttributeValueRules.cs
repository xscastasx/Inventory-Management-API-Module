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

        public async Task<ValidationResult> ValidateValuesCreationAsync(Product product, List<AttributeValueDTO> dtos)
        {
            var result = new ValidationResult();

            var definitions = await LoadDefinitionsAsync(product.ProductTypeId);

            ValidateInvalidDefinitions(definitions, dtos, result);
            ValidateMissingRequiredAttributes(definitions, dtos, result);

            result.IsValid = result.Errors.Count == 0;
            return result;
        }


        private async Task<List<AttributeDefinition>> LoadDefinitionsAsync(int productTypeId)
        {
            return await _db.AttributeDefinitions
                .Where(d => d.ProductTypeId == productTypeId)
                .ToListAsync();
        }

        private void ValidateInvalidDefinitions(List<AttributeDefinition> definitions, List<AttributeValueDTO> dtos,
            ValidationResult result)
        {
            var invalidIds = dtos
                .Where(dto => !definitions.Any(d => d.Id == dto.AttributeDefinitionId))
                .Select(dto => dto.AttributeDefinitionId)
                .ToList();

            if (invalidIds.Any())
                result.Errors.Add(
                    _message.InvalidIds("AttributeDefinition", invalidIds)
                );
        }


        private void ValidateMissingRequiredAttributes(List<AttributeDefinition> definitions, List<AttributeValueDTO> dtos,
            ValidationResult result)
        {
            var missingRequired = definitions
                .Where(d => d.IsRequired)
                .Where(d => !dtos.Any(dto => dto.AttributeDefinitionId == d.Id))
                .Select(d => d.Name)
                .ToList();

            if (missingRequired.Any())
                result.Errors.Add(
                    _message.MissingRequiredAttributes(missingRequired)
                );
        }

    }
}
