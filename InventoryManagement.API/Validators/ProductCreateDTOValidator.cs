using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Validators
{
    /// <summary>
    /// Fluent Validation for Product Create DTO
    /// </summary>
    public class ProductCreateDTOValidator : AbstractValidator<ProductCreateDTO>
    {
        #region Fields
        private readonly AppDbContext _db;
        private readonly IMessageCatalog _message;
        private readonly IProductTypeRules _productTypeRules;
        #endregion

        #region Constructor
        public ProductCreateDTOValidator(AppDbContext db, IMessageCatalog messageCatalog, IProductTypeRules productTypeRules)
        {
            _db = db;
            _message = messageCatalog;
            _productTypeRules = productTypeRules;

            RuleFor(p => p.ProductTypeId)
        .NotEmpty().WithErrorCode("ProductType.Id.Empty")
        .WithMessage(_message.EmptyString("Product type"))

        .MustAsync(async (productTypeId, ct) =>
            await _productTypeRules.ProductTypeExistsAsync(productTypeId))
        .WithErrorCode("ProductType.Id.NotFound")
        .WithMessage(_message.EntityNotExists("Product type"))
        .When(p => p.ProductTypeId != 0)

        .MustAsync(async (productTypeId, ct) =>
            await _productTypeRules.ProductTypeHasDefinitionsAsync(productTypeId))
        .WithErrorCode("ProductType.HasNo.Definitions")
        .WithMessage(_message.EntityWithNoEntity("Product type", "attribute definition"))
        .When(p => p.ProductTypeId != 0);

        }
        #endregion
    }
}
