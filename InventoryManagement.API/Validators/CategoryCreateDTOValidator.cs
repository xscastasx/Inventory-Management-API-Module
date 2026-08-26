using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models;
using Microsoft.EntityFrameworkCore;
namespace InventoryManagement.API.Validators
{
    /// <summary>
    /// Fluent Validator for Category Create DTO
    /// </summary>
    public class CategoryCreateDTOValidator : AbstractValidator<CategoryCreateDTO>
    {
        #region Fields
        private readonly AppDbContext _db;
        private readonly IMessageCatalog _message;
        #endregion

        #region Constructor
        public CategoryCreateDTOValidator(AppDbContext db, IMessageCatalog messageCatalog)
        {
            _db = db;
            _message = messageCatalog;

            RuleFor(x => x.Name)
                .NotEmpty().WithErrorCode("Category.Name.Empty")
                .WithMessage(_message.EmptyString("Category"))

            .MustAsync(async (name, ct) =>
                !await _db.Categories.AnyAsync(c => c.Name == name, ct))
            .WithErrorCode("Category.Name.Exists")
            .WithMessage(_message.EntityNameExists("Category"));
        }
        #endregion
    }
}
