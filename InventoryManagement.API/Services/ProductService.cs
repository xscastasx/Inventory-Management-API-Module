using FluentValidation;
using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Products;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.ProductType;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _db;
        private readonly ServiceHelpers _helpers;
        private readonly IProductFactory _factory;
        private readonly IProductRules _rules;
        private readonly IProductUpdater _updater;
        private readonly IMessageCatalog _message;
        private readonly ProductCreateDTOValidator _validator;

        public ProductService(AppDbContext db, ServiceHelpers helpers, 
            IProductFactory factory, IProductRules rules, IProductUpdater updater,
            IMessageCatalog messageCatalog, ProductCreateDTOValidator validator)
        {
            _db = db;
            _helpers = helpers;
            _factory = factory;
            _rules = rules;
            _updater = updater;
            _message = messageCatalog;
            _validator = validator;
        }

        public async Task<Result<ProductReadDTO>> CreateProductAsync(ProductCreateDTO dto)
        {
            var validation = await _validator.ValidateAsync(dto); //Runs the validation for a Product creation, see method

            if (!validation.IsValid)
            {
                var errors = validation.Errors
             .Select(f => Error.Validation(f.ErrorCode, f.ErrorMessage))
             .ToList();
                return Result<ProductReadDTO>.Failure(errors); //Returns all possible errors
            }

            var product = await _factory.CreateAsync(dto);

            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            var dtoRead = ProductMapper.ToReadDTO(product);

            return Result<ProductReadDTO>.Success(dtoRead);
        }

        public async Task<Result<ProductReadDTO?>> GetProductByIdAsync(int id) 
        {
            var result = await _db.Products.Include(p => p.ProductType).FirstOrDefaultAsync(p => p.Id == id);

            if (result == null)
            { var error = Error.NotFound("Product.Id.NotFound", _message.NotFound("Product"));
                return Result<ProductReadDTO?>.Failure(new List<Error> { error });
            }
            return Result<ProductReadDTO?>.Success(ProductMapper.ToReadDTO(result));

        }
        public async Task<Result<List<ProductReadDTO>>> GetAllProductAsync()
        {
            var results = await _db.Products.Include(p => p.ProductType).ToListAsync();

            var dtoRead = results.Select(ProductMapper.ToReadDTO).ToList(); //Maps to List<ProductTypeReadDTO>

            return Result<List<ProductReadDTO>>.Success(dtoRead);

        }


        /*public async Task<Result<PagedResponse<ProductReadDTO>>> GetProductsAsync(ProductQueryDTO dto) //Service for Reading products
        {
            IQueryable<Product> query = _db.Products
    .Include(p => p.ProductType)
    .ThenInclude(pt => pt.Category)
    .Include(p => p.AttributeValues)
        .ThenInclude(av => av.AttributeDefinition);


            // Apply pipeline
            query = ApplyFilters(query, dto.Filter); //Adds filters to the query
            query = ApplySorting(query, dto.Sort); //Adds sorting to the query

            // Count BEFORE pagination
            int totalCount = await query.CountAsync();

            // Apply pagination
            query = ApplyPagination(query, dto.Pagination);

            // Fetch items
            var items = await query.ToListAsync(); //Stores all the fetched items into a list

            var dtoList = items.Select(ProductMapper.ToReadDTO).ToList();

            // Build response
           var pagedResult = new PagedResponse<ProductReadDTO>
            {
                Items = dtoList,
                TotalCount = totalCount,
                Page = dto.Pagination.Page,
                PageSize = dto.Pagination.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)dto.Pagination.PageSize)
            };

            return Result<PagedResponse<ProductReadDTO>>.Success(pagedResult);

        }

        private IQueryable<Product> ApplyFilters(IQueryable<Product> query, ProductFilterDTO filter) //DTO to Entity
        {
            if (filter is null)
                return query;

            // Category filter
            if (filter.CategoryId.HasValue)
            {
                query = query.Where(p => p.ProductType.CategoryId == filter.CategoryId);
            }

            //ProductType filter
            if (filter.ProductTypeId.HasValue)
            {
                query = query.Where(p => p.ProductTypeId == filter.ProductTypeId);
            }

            // Name filter (case-insensitive)
            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                var name = filter.Name.ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(name));
            }

            // Global Search filter
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.ToLower();

                query = query.Where(p =>
                    p.Name.ToLower().Contains(search) ||
                    p.ProductType.Name.ToLower().Contains(search) ||
                    p.ProductType.Category.Name.ToLower().Contains(search)
                );
            }

            return query;
        }

        private IQueryable<Product> ApplySorting(IQueryable<Product> query, ProductSortDTO sort) //DTO to Entity
        {
            if (sort is null || string.IsNullOrWhiteSpace(sort.SortBy))
                return query;

            var sortBy = sort.SortBy.ToLower();

            switch (sortBy)
            {
                case "name":
                    query = sort.SortDescending
                        ? query.OrderByDescending(p => p.Name)
                        : query.OrderBy(p => p.Name);
                    break;

                case "category":
                    query = sort.SortDescending
                        ? query.OrderByDescending(p => p.ProductType.Category.Name)
                        : query.OrderBy(p => p.ProductType.Category.Name);
                    break;
                case "producttype":
                    query = sort.SortDescending
                        ? query.OrderByDescending(p => p.ProductType.Name)
                        : query.OrderBy(p => p.ProductType.Name);
                    break;
            }

            return query;
        }

        private IQueryable<Product> ApplyPagination(IQueryable<Product> query, PaginationDTO pagination) //DTO to Entity
        {
            if (pagination is null)
                return query;

            int page = pagination.Page < 1 ? 1 : pagination.Page;
            int pageSize = pagination.PageSize < 1 ? 20 : pagination.PageSize;

            int skip = (page - 1) * pageSize;

            query = query.Skip(skip).Take(pageSize);

            return query;
        }*/

        public async Task<Result<ProductReadDTO?>> UpdateProductAsync(int id, ProductUpdateDTO dto) //DTO to Entity
        {
            var entity = await _db.Products.FindAsync(id);

            if (entity == null)
            {
                var error = Error.NotFound("Product.NotFound", _message.NotFound("Product"));
                return Result<ProductReadDTO?>.Failure(new List<Error> { error});
            }

            var updateResult = await _updater.ApplyUpdatesAsync(entity, dto);
            if (!updateResult.IsSuccess)
                return Result<ProductReadDTO?>.Failure(updateResult.Errors);

            await _db.SaveChangesAsync();

            var dtoRead = ProductMapper.ToReadDTO(entity);

            return Result<ProductReadDTO?>.Success(dtoRead);
        }

        public async Task<Result<bool>> DeleteProductAsync(int id)
        {
            var entity= await _db.Products.FindAsync(id);
            if (entity == null)
            {
                var error = Error.NotFound("Product.NotFound", _message.NotFound("Product"));
                return Result<bool>.Failure(new List<Error> { error });
            }

            if (!await _rules.CanDeleteAsync(id))
            {
                var error = Error.BusinessRule("Product.HasStock", _message.HasAssignedValues("Product", "stock"));
                return Result<bool>.Failure(new List<Error> { error });
            }

            _db.Products.Remove(entity);
            await _db.SaveChangesAsync();

            return Result<bool>.Success(true);
        }

        /*public async Task<Result<List<ProductReadDTO>>> SearchProductsAsync(string query)
        {
            var q = query.ToLower();

            if (string.IsNullOrWhiteSpace(query))
                return Result<List<ProductReadDTO>>.Fail(_message.EmptyString("Query"));

            var results = await _db.Products.Include(p => p.ProductType)
                .ThenInclude(pt => pt.Category)
                .Where(p =>
    p.Name.ToLower().Contains(q) ||
    p.ProductType.Name.ToLower().Contains(q) ||
    p.ProductType.Category.Name.ToLower().Contains(q))
                .ToListAsync();

            if (results.Count == 0)
                return Result<List<ProductReadDTO>>.Fail(_message.NoResults("products"));

            var dtoList = results.Select(ProductMapper.ToReadDTO).ToList();

            return Result<List<ProductReadDTO>>.Ok(dtoList);
        }*/
    }
}
