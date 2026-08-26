using FluentValidation;
using InventoryManagement.API.Models.DTOs.Search;

namespace InventoryManagement.API.Validators
{
    /// <summary>
    /// Fluent Validation for Search Query DTO
    /// </summary>
    public class SearchQueryDTOValidator : AbstractValidator<SearchQueryDTO>
    {
        #region Constructor
        public SearchQueryDTOValidator()
        {
            // Search text (optional but must be reasonable)
            RuleFor(x => x.Search)
                .MaximumLength(200)
                .WithMessage("Search text cannot exceed 200 characters.");

            // Pagination
            RuleFor(x => x.Pagination)
                .NotNull()
                .WithMessage("Pagination is required.")
                .SetValidator(new PaginationDTOValidator());

            // Sorting
            When(x => x.Sort != null, () =>
            {
                RuleFor(x => x.Sort)
                    .SetValidator(new SearchSortDTOValidator());
            });

            // At least one entity must be included
            RuleFor(x => x)
                .Must(x =>
                    x.IncludeCategories ||
                    x.IncludeProductTypes ||
                    x.IncludeAttributeDefinitions ||
                    x.IncludeProducts ||
                    x.IncludeAttributeValues
                )
                .WithMessage("At least one entity type must be included in the search.");
        }
        #endregion
    }
}
