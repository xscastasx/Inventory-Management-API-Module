using FluentValidation;
using InventoryManagement.API.Models;

namespace InventoryManagement.API.Validators
{
    public class ProductQueryDTOValidator : AbstractValidator<ProductQueryDTO>
    {
        public ProductQueryDTOValidator()
        {
            RuleFor(x => x.Filter).SetValidator(new ProductFilterDTOValidator());
            RuleFor(x => x.Sort).SetValidator(new ProductSortDTOValidator());
            RuleFor(x => x.Pagination).SetValidator(new PaginationDTOValidator());
        }
    }

}
