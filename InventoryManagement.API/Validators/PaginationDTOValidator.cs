using FluentValidation;
using InventoryManagement.API.Models.DTOs.Search;

namespace InventoryManagement.API.Validators
{
    public class PaginationDTOValidator : AbstractValidator<PaginationDTO>
    {
        public PaginationDTOValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThan(0)
                .WithMessage("Page must be at least 1.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("PageSize must be between 1 and 100.");
        }
    }

}
