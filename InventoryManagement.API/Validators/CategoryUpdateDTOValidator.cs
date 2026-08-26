using FluentValidation;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.DTOs.Categories;
namespace InventoryManagement.API.Validators
{
    public class CategoryUpdateDTOValidator : AbstractValidator<CategoryUpdateDTO>
    {
        #region Fields
        private readonly IMessageCatalog _message;
        #endregion

        #region Constructor
        public CategoryUpdateDTOValidator(IMessageCatalog messageCatalog)
        {
            _message = messageCatalog;

            When(x => x.Name is not null, () =>
            {
                RuleFor(x => x.Name)
                    .NotEmpty().WithErrorCode("Category.Name.Empty")
                    .WithMessage(_message.EmptyString("Category"));
            });
        }
        #endregion
    }
}
