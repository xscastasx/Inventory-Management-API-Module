using FluentValidation;
using InventoryManagement.API.Models;

public class ProductUpdateDTOValidator : AbstractValidator<ProductUpdateDTO>
{
    public ProductUpdateDTOValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .When(x => x.Name is not null)
            .WithMessage("Name cannot be empty.");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .When(x => x.Price is not null)
            .WithMessage("Price must be greater than zero.");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0)
            .When(x => x.Stock is not null)
            .WithMessage("Stock cannot be negative.");
    }
}
