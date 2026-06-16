using FluentValidation;
using InventoryManagement.API.Models;

public class ProductTypeCreateDTOValidator : AbstractValidator<ProductTypeCreateDTO>
{
    public ProductTypeCreateDTOValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Product type name is required.");
    }
}
