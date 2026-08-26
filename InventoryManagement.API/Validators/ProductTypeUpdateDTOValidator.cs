using FluentValidation;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.DTOs.ProductType;

namespace InventoryManagement.API.Validators
{
    /// <summary>
    /// Fluent Validation for Product Type Update DTO
    /// </summary>
    public class ProductTypeUpdateDTOValidator : AbstractValidator<ProductTypeUpdateDTO>
    {
        #region Fields
        private readonly IMessageCatalog _message;
        #endregion

        #region Constructor
        public ProductTypeUpdateDTOValidator(IMessageCatalog messageCatalog)
        {
            _message = messageCatalog;

            When(x => x.Name is not null, () =>
            {
                RuleFor(x => x.Name)
                    .NotEmpty().WithErrorCode("ProductType.Name.Empty")
                    .WithMessage(_message.EmptyString("ProductType"));
            });
        }
        #endregion
    }
}


