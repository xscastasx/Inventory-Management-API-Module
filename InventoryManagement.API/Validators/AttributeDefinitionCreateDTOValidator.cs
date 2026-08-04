using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Models.DTOs.Attributes;
using Microsoft.EntityFrameworkCore;

public class AttributeDefinitionCreateDTOValidator : AbstractValidator<AttributeDefinitionCreateDTO>
{
    private readonly AppDbContext _db;
    private readonly IMessageCatalog _message;
    private readonly IProductTypeRules _productTypeRules;

    public AttributeDefinitionCreateDTOValidator(
    AppDbContext db,
    IMessageCatalog messageCatalog,
    IProductTypeRules productTypeRules)
    {
        _db = db;
        _message = messageCatalog;
        _productTypeRules = productTypeRules;

        RuleFor(ad => ad.Name)
            .NotEmpty().WithErrorCode("AttributeDefinition.Name.Empty")
            .WithMessage(_message.EmptyString("Attribute definition"))
            .MustAsync(async (name, ct) =>
                !await _db.AttributeDefinitions.AnyAsync(ad => ad.Name == name, ct))
            .WithErrorCode("AttributeDefinition.Name.Exists")
            .WithMessage(_message.EntityNameExists("Attribute definition"));

        RuleFor(ad => ad.ProductTypeId)
            .NotEmpty().WithErrorCode("ProductType.Id.Empty")
            .WithMessage(_message.EmptyString("Product type"))

            .MustAsync(async (productTypeId, ct) =>
                await _productTypeRules.ProductTypeExistsAsync(productTypeId))
            .WithErrorCode("ProductType.Id.NotFound")
            .WithMessage(_message.EntityNotExists("Product type"))
            .When(ad => ad.ProductTypeId != 0);
    }

}

