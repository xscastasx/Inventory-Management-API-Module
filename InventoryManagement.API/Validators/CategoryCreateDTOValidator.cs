using FluentValidation;
using InventoryManagement.API.Models;
namespace InventoryManagement.API.Validators
{
    public class CategoryCreateDTOValidator : AbstractValidator<CategoryCreateDTO>
    {
        public CategoryCreateDTOValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Category name is required");
        }
    }
}
