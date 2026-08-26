using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Models.DTOs.Attributes;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Fluent Validator for AttributeDefinitionCreateDTO
/// </summary>
public class AttributeDefinitionCreateDTOValidator : AbstractValidator<AttributeDefinitionCreateDTO>
{
    #region Fields
    private readonly AppDbContext _db;
    private readonly IMessageCatalog _message;
    private readonly IProductTypeRules _productTypeRules;
    private readonly ITenantContext _tenant;
    private readonly IAttributeDefinitionRules _rules;
    #endregion

    #region Constructor
    public AttributeDefinitionCreateDTOValidator(
    AppDbContext db,
    IMessageCatalog messageCatalog,
    IProductTypeRules productTypeRules,
    ITenantContext tenant,
    IAttributeDefinitionRules rules)
    {
        _db = db;
        _message = messageCatalog;
        _productTypeRules = productTypeRules;
        _tenant = tenant;
        _rules = rules;

        //This one checks if the ProductType exists in the db
        RuleFor(ad => ad.ProductTypeId)
            .NotEmpty()
                .WithErrorCode("ProductType.Id.Empty")
                .WithMessage(_message.EmptyString("Product type"))

            .MustAsync(async (productTypeId, ct) =>
                await _productTypeRules.ProductTypeExistsAsync(productTypeId))
            .WithErrorCode("ProductType.Id.NotFound")
            .WithMessage(_message.EntityNotExists("Product type"))
            .When(ad => ad.ProductTypeId != 0);

        //This one checks if the ProductTypeId belongs to the Tenant doing the request
        RuleFor(ad => ad.ProductTypeId)
            .NotEmpty()
                .WithErrorCode("ProductType.Id.Empty")
                .WithMessage(_message.EmptyId("Product type"))

            .MustAsync(async (dto, productTypeId, ct) =>
                await _productTypeRules.ProductTypeBelongsToTenantAsync(
                    productTypeId,
                    _tenant.ClientId
                ))
                .WithErrorCode("ProductType.TenantMismatch")
                .WithMessage(_message.TenantMismatchConflict("product type"));

        //This one checks the name of the Definition doesn't already exists
        RuleFor(ad => ad.Name)
            .NotEmpty()
                .WithErrorCode("AttributeDefinition.Name.Empty")
                .WithMessage(_message.EmptyString("Attribute definition"))

            .MustAsync(async (dto, name, ct) =>
                !await _rules.AttributeNameExistsAsync(dto.ProductTypeId, name, _tenant.ClientId, null))
                .WithErrorCode("AttributeDefinition.Name.Exists")
                .WithMessage(_message.EntityNameExists("attribute definition"));
    }
    #endregion
}

