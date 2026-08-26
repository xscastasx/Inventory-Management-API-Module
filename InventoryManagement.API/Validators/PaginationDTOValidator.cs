using FluentValidation;
using InventoryManagement.API.Models.DTOs.Search;

namespace InventoryManagement.API.Validators
{
    /// <summary>
    /// Fluent Validation for Pagination DTO
    /// </summary>
    public class PaginationDTOValidator : AbstractValidator<PaginationDTO>
    {
        #region Constructor
        public PaginationDTOValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThan(0)
                .WithMessage("Page must be at least 1.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("PageSize must be between 1 and 100.");
        }
        #endregion
    }

}
