using FluentValidation;
using InventoryManagement.API.Models;

public class AttributeDefinitionCreateDTOValidator : AbstractValidator<AttributeDefinitionCreateDTO>
{
    public AttributeDefinitionCreateDTOValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Attribute name is required.");
    }
}
