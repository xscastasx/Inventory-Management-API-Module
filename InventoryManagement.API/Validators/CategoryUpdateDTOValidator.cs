using FluentValidation;
using InventoryManagement.API.Models.DTOs.Categories;
namespace InventoryManagement.API.Validators
{
    public class CategoryUpdateDTOValidator : AbstractValidator<CategoryUpdateDTO>
    {
        public CategoryUpdateDTOValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty()
            .When(x => x.Name is not null)
            .WithMessage("Name cannot be empty.");
        }
    }
}
