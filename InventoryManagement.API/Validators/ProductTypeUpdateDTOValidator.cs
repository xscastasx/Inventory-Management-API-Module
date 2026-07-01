using FluentValidation;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.DTOs.ProductType;

namespace InventoryManagement.API.Validators
{
    public class ProductTypeUpdateDTOValidator : AbstractValidator<ProductTypeUpdateDTO>
    {
        private readonly IMessageCatalog _message;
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
    }
}


