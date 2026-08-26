using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Models.DTOs.ProductType;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Validators
{
    /// <summary>
    /// Fluent Validation for Product Type Create DTO
    /// </summary>
    public class ProductTypeCreateDTOValidator : AbstractValidator<ProductTypeCreateDTO>
    {
        #region Fields
        private readonly AppDbContext _db;
        private readonly IMessageCatalog _message;
        private readonly ICategoryRules _categoryRules;
        #endregion

        #region Constructor
        public ProductTypeCreateDTOValidator(AppDbContext db, IMessageCatalog messageCatalog, ICategoryRules categoryRules)
        {
            _db = db;
            _message = messageCatalog;
            _categoryRules = categoryRules;

            RuleFor(productType => productType.Name)
                .NotEmpty().WithErrorCode("ProductType.Name.Empty")
                .WithMessage(_message.EmptyString("ProductType"))

            .MustAsync(async (name, ct) =>
                !await _db.ProductTypes.AnyAsync(productType => productType.Name == name, ct))
            .WithErrorCode("ProductType.Name.Exists")
            .WithMessage(_message.EntityNameExists("ProductType"));

            RuleFor(pt => pt.CategoryId)
        .NotNull()
        .MustAsync(async (categoryId, ct) =>
            await _categoryRules.CategoryExistsAsync(categoryId))
        .WithErrorCode("Category.Id.NotFound")
        .WithMessage(_message.EntityNotExists("Category"));
        }
        #endregion
    }
}