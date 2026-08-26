using FluentValidation;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models;

namespace InventoryManagement.API.Validators
{
    /// <summary>
    /// Fluent Validation for Product Update DTO
    /// </summary>
    public class ProductUpdateDTOValidator : AbstractValidator<ProductUpdateDTO>
    {
        #region Fields
        private readonly IMessageCatalog _message;
        #endregion

        #region Constructor
        public ProductUpdateDTOValidator(IMessageCatalog messageCatalog)
        {
            _message = messageCatalog;

            When(x => x.Name is not null, () =>
            {
                RuleFor(x => x.Name)
                    .NotEmpty().WithErrorCode("Product.Name.Empty")
                    .WithMessage(_message.EmptyString("Product"));
            });
        }
        #endregion
    }
}
