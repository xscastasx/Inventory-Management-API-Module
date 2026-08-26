using InventoryManagement.API.Configuration;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Products;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Search;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    public class ProductService : BaseService, IProductService
    {
        #region Fields
        private readonly AppDbContext _db;
        private readonly IProductFactory _factory;
        private readonly IProductRules _rules;
        private readonly IProductUpdater _updater;
        private readonly IMessageCatalog _message;
        private readonly ProductCreateDTOValidator _validator;
        private readonly ServiceHelpers _helper;
        #endregion

        #region Constructor
        public ProductService(AppDbContext db, ServiceHelpers helpers, 
            IProductFactory factory, IProductRules rules, IProductUpdater updater,
            IMessageCatalog messageCatalog, ProductCreateDTOValidator validator, ServiceHelpers helper)
            : base(db, messageCatalog, helper)
        {
            _db = db;
            _message = messageCatalog;
            _factory = factory;
            _rules = rules;
            _updater = updater;
            _validator = validator;
            _helper = helper;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Method for Creating a Product
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>Result.ProductReadDTO</returns>
        public async Task<Result<ProductReadDTO>> CreateProductAsync(ProductCreateDTO dto)
        {
            var validation = await _validator.ValidateAsync(dto);

            if (!validation.IsValid)
            return _helper.ValidationFailureFromFluent<ProductReadDTO>(validation);

            var result = await _factory.CreateAsync(dto);

            await AddAsync(result.Value);
            await SaveAsync();

            var dtoRead = ProductMapper.ToReadDTO(result.Value);

            return Result<ProductReadDTO>.Success(dtoRead);
        }

        /// <summary>
        /// Method for getting a Product by it's ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Result.ProductReadDTO</returns>
        public async Task<Result<ProductReadDTO?>> GetProductByIdAsync(int id) 
        {
            var result = await Query<Product>().AsNoTracking()
                .Include(p => p.ProductType)
                    .ThenInclude(pt => pt.AttributeDefinitions)
                .Include(p => p.AttributeValues)
                    .ThenInclude(av => av.AttributeDefinition)
                .FirstAsync(p => p.Id == id);

            if (result == null)
                return NotFound<ProductReadDTO?>("Product");

            var dtoRead = ProductMapper.ToReadDTO(result);

            return Result<ProductReadDTO?>.Success(dtoRead);

        }

        /// <summary>
        /// Method for getting all Products in the DB
        /// </summary>
        /// <returns></returns>
        public async Task<Result<List<ProductReadDTO>>> GetAllProductAsync()
        {
            var results = await Query<Product>().AsNoTracking()
    .Include(p => p.ProductType)
        .ThenInclude(pt => pt.AttributeDefinitions)
    .Include(p => p.AttributeValues)
        .ThenInclude(v => v.AttributeDefinition)
    .ToListAsync();

            var dtoRead = results.Select(ProductMapper.ToReadDTO).ToList(); //Maps to List<ProductTypeReadDTO>

            return Result<List<ProductReadDTO>>.Success(dtoRead);

        }

    //    /// <summary>
    //    /// 
    //    /// </summary>
    //    /// <param name="dto"></param>
    //    /// <returns></returns>
    //    public async Task<Result<PagedResponse<ProductReadDTO>>> GetProductsAsync(ProductQueryDTO dto) //Service for Reading products
    //    {
    //        IQueryable<Product> query = _db.Products
    //.Include(p => p.ProductType)
    //.ThenInclude(pt => pt.Category)
    //.Include(p => p.AttributeValues)
    //    .ThenInclude(av => av.AttributeDefinition);


    //        // Apply pipeline
    //        query = ApplyFilters(query, dto.Filter); //Adds filters to the query
    //        query = ApplySorting(query, dto.Sort); //Adds sorting to the query

    //        // Count BEFORE pagination
    //        int totalCount = await query.CountAsync();

    //        // Apply pagination
    //        query = ApplyPagination(query, dto.Pagination);

    //        // Fetch items
    //        var items = await query.ToListAsync(); //Stores all the fetched items into a list

    //        var dtoList = items.Select(ProductMapper.ToReadDTO).ToList();

    //        // Build response
    //       var pagedResult = new PagedResponse<ProductReadDTO>
    //        {
    //            Items = dtoList,
    //            TotalCount = totalCount,
    //            Page = dto.Pagination.Page,
    //            PageSize = dto.Pagination.PageSize,
    //            TotalPages = (int)Math.Ceiling(totalCount / (double)dto.Pagination.PageSize)
    //        };

    //        return Result<PagedResponse<ProductReadDTO>>.Success(pagedResult);

    //    }

    //    private IQueryable<Product> ApplyFilters(IQueryable<Product> query, ProductFilterDTO filter) //DTO to Entity
    //    {
    //        if (filter is null)
    //            return query;

    //        // Category filter
    //        if (filter.CategoryId.HasValue)
    //        {
    //            query = query.Where(p => p.ProductType.CategoryId == filter.CategoryId);
    //        }

    //        //ProductType filter
    //        if (filter.ProductTypeId.HasValue)
    //        {
    //            query = query.Where(p => p.ProductTypeId == filter.ProductTypeId);
    //        }

    //        // Name filter (case-insensitive)
    //        if (!string.IsNullOrWhiteSpace(filter.Name))
    //        {
    //            var name = filter.Name.ToLower();
    //            query = query.Where(p => p.Name.ToLower().Contains(name));
    //        }

    //        // Global Search filter
    //        if (!string.IsNullOrWhiteSpace(filter.Search))
    //        {
    //            var search = filter.Search.ToLower();

    //            query = query.Where(p =>
    //                p.Name.ToLower().Contains(search) ||
    //                p.ProductType.Name.ToLower().Contains(search) ||
    //                p.ProductType.Category.Name.ToLower().Contains(search)
    //            );
    //        }

    //        return query;
    //    }

    //    private IQueryable<Product> ApplySorting(IQueryable<Product> query, ProductSortDTO sort) //DTO to Entity
    //    {
    //        if (sort is null || string.IsNullOrWhiteSpace(sort.SortBy))
    //            return query;

    //        var sortBy = sort.SortBy.ToLower();

    //        switch (sortBy)
    //        {
    //            case "name":
    //                query = sort.SortDescending
    //                    ? query.OrderByDescending(p => p.Name)
    //                    : query.OrderBy(p => p.Name);
    //                break;

    //            case "category":
    //                query = sort.SortDescending
    //                    ? query.OrderByDescending(p => p.ProductType.Category.Name)
    //                    : query.OrderBy(p => p.ProductType.Category.Name);
    //                break;
    //            case "producttype":
    //                query = sort.SortDescending
    //                    ? query.OrderByDescending(p => p.ProductType.Name)
    //                    : query.OrderBy(p => p.ProductType.Name);
    //                break;
    //        }

    //        return query;
    //    }

    //    private IQueryable<Product> ApplyPagination(IQueryable<Product> query, PaginationDTO pagination) //DTO to Entity
    //    {
    //        if (pagination is null)
    //            return query;

    //        int page = pagination.Page < 1 ? 1 : pagination.Page;
    //        int pageSize = pagination.PageSize < 1 ? 20 : pagination.PageSize;

    //        int skip = (page - 1) * pageSize;

    //        query = query.Skip(skip).Take(pageSize);

    //        return query;
    //    }

        /// <summary>
        /// Method for updating a Product
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns>Result.ProductReadDTO</returns>
        public async Task<Result<ProductReadDTO?>> UpdateProductAsync(int id, ProductUpdateDTO dto)
        {
            var entity = await FindOrNotFoundAsync<Product>(id);

            if (!entity.IsSuccess)
                return Result<ProductReadDTO?>.Failure(entity.Errors);

            var updateResult = await _updater.ApplyUpdatesAsync(entity.Value, dto);
            if (!updateResult.IsSuccess)
                return Result<ProductReadDTO?>.Failure(updateResult.Errors);

            await SaveAsync();

            var dtoRead = ProductMapper.ToReadDTO(entity.Value);

            return Result<ProductReadDTO?>.Success(dtoRead);
        }

        /// <summary>
        /// Method for Deleting a Product
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Result.Bool</returns>
        public async Task<Result<bool>> DeleteProductAsync(int id)
        {
            var entity = await FindOrNotFoundAsync<Product>(id);

            if (!entity.IsSuccess)
                return Result<bool>.Failure(entity.Errors);

            if (!await _rules.CanDeleteAsync(id))
                return BusinessRule<bool>("Product", "DeleteNotAllowed", 
                    _message.HasAssignedValues("Product", "stock"));

            _db.Products.Remove(entity.Value);
            await SaveAsync();

            return Result<bool>.Success(true);
        }
        #endregion
    }
}
