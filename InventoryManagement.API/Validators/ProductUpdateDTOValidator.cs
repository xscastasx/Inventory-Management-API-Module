using FluentValidation;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models;

public class ProductUpdateDTOValidator : AbstractValidator<ProductUpdateDTO>
{
    private readonly IMessageCatalog _message;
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
}
