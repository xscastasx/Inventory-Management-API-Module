using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.DTOs.Attributes;
using Microsoft.EntityFrameworkCore;
using InventoryManagement.API.Models;
using InventoryManagement.API.Interfaces.AttributeValues;

public class AttributeValuesCreationValidator
    : AbstractValidator<AttributeValuesCreationModel>
{
    private readonly AppDbContext _db;
    private readonly IMessageCatalog _message;
    private readonly IAttributeValueService _service;

    public AttributeValuesCreationValidator(AppDbContext db, IMessageCatalog message, IAttributeValueService service)
    {
        _db = db;
        _message = message;
        _service = service;

        RuleFor(x => x)
            .MustAsync(HaveValidDefinitions)
            .WithMessage(model => _message.InvalidIds(
                "AttributeDefinition",
                GetInvalidIds(model)
            ));

        RuleFor(x => x)
            .MustAsync(HaveAllRequiredAttributes)
            .WithMessage(model => _message.MissingRequiredAttributes(
                GetMissingRequired(model)
            ));
    }

    private async Task<bool> HaveValidDefinitions(
        AttributeValuesCreationModel model,
        CancellationToken token)
    {
        var definitions = await LoadDefinitionsAsync(model.Product.ProductTypeId);

        return !GetInvalidIds(model).Any();
    }

    private async Task<bool> HaveAllRequiredAttributes(
        AttributeValuesCreationModel model,
        CancellationToken token)
    {
        var definitions = await LoadDefinitionsAsync(model.Product.ProductTypeId);

        return !GetMissingRequired(model).Any();
    }

    private async Task<List<AttributeDefinition>> LoadDefinitionsAsync(int productTypeId)
    {
        return await _db.AttributeDefinitions
            .Where(d => d.ProductTypeId == productTypeId)
            .ToListAsync();
    }

    private List<int> GetInvalidIds(AttributeValuesCreationModel model)
    {
        var definitions = _db.AttributeDefinitions
            .Where(d => d.ProductTypeId == model.Product.ProductTypeId)
            .ToList();

        return model.Dtos
            .Where(dto => !definitions.Any(d => d.Id == dto.AttributeDefinitionId))
            .Select(dto => dto.AttributeDefinitionId)
            .ToList();
    }

    private List<string> GetMissingRequired(AttributeValuesCreationModel model)
    {
        var definitions = _db.AttributeDefinitions
            .Where(d => d.ProductTypeId == model.Product.ProductTypeId)
            .ToList();

        return definitions
            .Where(d => d.IsRequired)
            .Where(d => !model.Dtos.Any(dto => dto.AttributeDefinitionId == d.Id))
            .Select(d => d.Name)
            .ToList();
    }
}

