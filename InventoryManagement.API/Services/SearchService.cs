using InventoryManagement.API.Configuration;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Search;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    /// <summary>
    /// Service for Search
    /// </summary>
    public class SearchService : BaseService, ISearchService
    {
        #region Fields 
        #endregion
        #region Constructor
        public SearchService(AppDbContext db, IMessageCatalog message, ServiceHelpers helper) 
            : base(db, message, helper) { }

        #endregion 
        #region Methods 
        /// <summary>
        /// Method for executing the search Query
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>Result.PagedResponse.SerarchResponse</returns>
        public async Task<Result<PagedResponse<SearchResponse>>> SearchAsync(SearchQueryDTO dto)
        {
            var search = dto.Search?.ToLower() ?? "";

            var response = new SearchResponse();
            
            //Query for Category
            IQueryable<Category> categoryQuery = _db.Categories;

            if (dto.IncludeCategories && !string.IsNullOrWhiteSpace(search))
            {
                categoryQuery = categoryQuery.Where(c => c.Name.ToLower().Contains(search));
            }

            int categoryCount = await categoryQuery.CountAsync();

            categoryQuery = ApplyPagination(categoryQuery, dto.Pagination);

            var categoryEntities = await categoryQuery.ToListAsync();

            response.Categories = categoryEntities
                .Select(CategoryMapper.ToReadDTO)
                .ToList();

            //Query for ProductType
            IQueryable<ProductType> productTypeQuery = _db.ProductTypes.Include(pt => pt.Category);

            if (dto.IncludeProductTypes && !string.IsNullOrWhiteSpace(search))
            {
                productTypeQuery = productTypeQuery.Where(pt =>
                    pt.Name.ToLower().Contains(search) ||
                    pt.Category.Name.ToLower().Contains(search)
                );
            }

            int productTypeCount = await productTypeQuery.CountAsync();

            productTypeQuery = ApplyPagination(productTypeQuery, dto.Pagination);

            var productTypeEntities = await productTypeQuery.ToListAsync();

            response.ProductTypes = productTypeEntities
                .Select(ProductTypeMapper.ToReadDTO)
                .ToList();

            //Query for AttributeDefinition
            IQueryable<AttributeDefinition> attributeDefQuery = _db.AttributeDefinitions;

            if (dto.IncludeAttributeDefinitions && !string.IsNullOrWhiteSpace(search))
            {
                attributeDefQuery = attributeDefQuery.Where(ad =>
                    ad.Name.ToLower().Contains(search)
                );
            }

            int attributeDefCount = await attributeDefQuery.CountAsync();

            attributeDefQuery = ApplyPagination(attributeDefQuery, dto.Pagination);

            var attributeDefEntities = await attributeDefQuery.ToListAsync();

            response.AttributeDefinitions = attributeDefEntities
                .Select(AttributeDefinitionMapper.ToReadDTO)
                .ToList();

            //Query for Product
            IQueryable<Product> productQuery = _db.Products
                .Include(p => p.ProductType)
                .ThenInclude(pt => pt.Category)
                .Include(p => p.AttributeValues)
                .ThenInclude(av => av.AttributeDefinition);

            if (dto.IncludeProducts && !string.IsNullOrWhiteSpace(search))
            {
                productQuery = productQuery.Where(p =>
                    p.Name.ToLower().Contains(search) ||
                    p.ProductType.Name.ToLower().Contains(search) ||
                    p.ProductType.Category.Name.ToLower().Contains(search)
                );
            }

            productQuery = ApplySorting(productQuery, dto.Sort);

            int productCount = await productQuery.CountAsync();

            productQuery = ApplyPagination(productQuery, dto.Pagination);

            var productEntities = await productQuery.ToListAsync();

            response.Products = productEntities
                .Select(ProductMapper.ToReadDTO)
                .ToList();

            //Query for AttributeValues
            IQueryable<AttributeValue> attributeValueQuery = _db.AttributeValues
                .Include(av => av.AttributeDefinition);

            if (dto.IncludeAttributeValues && !string.IsNullOrWhiteSpace(search))
            {
                attributeValueQuery = attributeValueQuery.Where(av =>
                    av.Value.ToLower().Contains(search) ||
                    av.AttributeDefinition.Name.ToLower().Contains(search)
                );
            }

            int attributeValueCount = await attributeValueQuery.CountAsync();

            attributeValueQuery = ApplyPagination(attributeValueQuery, dto.Pagination);

            var attributeValueEntities = await attributeValueQuery.ToListAsync();

            response.AttributeValues = attributeValueEntities
                .Select(AttributeValueMapper.ToReadDTO)
                .ToList();

            //Build PagedResponse
            int totalCount =
                categoryCount +
                productTypeCount +
                attributeDefCount +
                productCount +
                attributeValueCount;

            var paged = new PagedResponse<SearchResponse>
            {
                Items = new List<SearchResponse> { response },
                TotalCount = totalCount,
                Page = dto.Pagination.Page,
                PageSize = dto.Pagination.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)dto.Pagination.PageSize)
            };

            return Result<PagedResponse<SearchResponse>>.Success(paged);
        }

        /// <summary>
        /// Method for apply the pagination to the different queries
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="pagination"></param>
        /// <returns></returns>
        private IQueryable<T> ApplyPagination<T>(IQueryable<T> query, PaginationDTO pagination)
        {
            if (pagination is null)
                return query;

            int page = pagination.Page < 1 ? 1 : pagination.Page;
            int pageSize = pagination.PageSize < 1 ? 20 : pagination.PageSize;

            int skip = (page - 1) * pageSize;

            return query.Skip(skip).Take(pageSize);
        }

        /// <summary>
        /// Method for sorting the differente queries
        /// </summary>
        /// <param name="query"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        private IQueryable<Product> ApplySorting(IQueryable<Product> query, SearchSortDTO sort)
        {
            if (sort is null || string.IsNullOrWhiteSpace(sort.SortBy))
                return query;

            var sortBy = sort.SortBy.ToLower();

            return sortBy switch
            {
                "name" => sort.SortDescending
                    ? query.OrderByDescending(p => p.Name)
                    : query.OrderBy(p => p.Name),

                "category" => sort.SortDescending
                    ? query.OrderByDescending(p => p.ProductType.Category.Name)
                    : query.OrderBy(p => p.ProductType.Category.Name),

                "producttype" => sort.SortDescending
                    ? query.OrderByDescending(p => p.ProductType.Name)
                    : query.OrderBy(p => p.ProductType.Name),

                _ => query
            };
        }
        #endregion 
    }
}
