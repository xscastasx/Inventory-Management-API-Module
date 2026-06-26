using InventoryManagement.API.Data;
using InventoryManagement.API.Exceptions;
using InventoryManagement.API.Factory;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Rules;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace InventoryManagement.API.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _db;
        private readonly ServiceHelpers _helpers;
        private readonly IProductFactory _productFactory;
        private readonly IProductRules _productRules;

        public ProductService(AppDbContext db, ServiceHelpers helpers, IProductFactory productFactory, IProductRules productRules)
        {
            _db = db;
            _helpers = helpers;
            _productFactory = productFactory;
            _productRules = productRules;
        }

        public async Task<ApiResponse<ProductReadDTO>> CreateProductAsync(ProductCreateDTO dto)
        {
            var validation = await _helpers.ValidateProductForCreationAsync(dto);

            if (!validation.IsValid)
                return ApiResponse<ProductReadDTO>.Fail(validation.Errors);

            var product = await _productFactory.CreateAsync(dto);

            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            var dtoRead = ProductMapper.ToReadDTO(product);

            return ApiResponse<ProductReadDTO>.Ok(dtoRead);
        }




        public async Task<List<Product>> GetAllProductsAsync() //
        {
            return await _db.Products
                .Include(p => p.ProductType)
                    .ThenInclude(pt => pt.Category)
                .Include(p => p.AttributeValues)
                .ToListAsync();
        }


        public async Task<ProductReadDTO?> GetProductByIdAsync(int id)
        {
            var product = await _db.Products
                .Include(p => p.ProductType)
                .ThenInclude(pt => pt.Category)
                .Include(p => p.AttributeValues)
                .ThenInclude(av => av.AttributeDefinition)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return null;

            return ProductMapper.ToReadDTO(product);
        }

        public async Task<PagedResponse<ProductReadDTO>> GetProductsAsync(ProductQueryDTO dto) //Service for Reading products
        {
            IQueryable<Product> query = _db.Products.Include(p => p.ProductType);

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
            return new PagedResponse<ProductReadDTO>
            {
                Items = dtoList,
                TotalCount = totalCount,
                Page = dto.Pagination.Page,
                PageSize = dto.Pagination.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)dto.Pagination.PageSize)
            };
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
        }

        public async Task<ProductReadDTO?> UpdateProductAsync(int id, ProductUpdateDTO dto) //DTO to Entity
        {
            var product = await _db.Products.FindAsync(id);
            if (product is null)
                return null; //Here

            if (dto.Name is not null)
            {
                if (await _helpers.ProductNameExistsAsync(dto.Name))
                    throw new ConflictException("A product with that name already exists."); //Here

                product.Name = dto.Name;
            }

            await _db.SaveChangesAsync();

            var updatedProduct = ProductMapper.ToReadDTO(product);

            return updatedProduct;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product is null)
                return false; //Here False

            if (!await _productRules.CanDelete(product))
                return false;

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();

            return true;
        }

        /*private bool TryParseTypedValue(AttributeDataType dataType, string value,
    out decimal? number, out bool? boolean, out DateTime? date)

        {
            number = null;
            boolean = null;
            date = null;

            switch (dataType)
            {
                case AttributeDataType.Number:
                case AttributeDataType.Decimal:
                    if (decimal.TryParse(value, out var n))
                    {
                        number = n;
                        return true;
                    }
                    return false;

                case AttributeDataType.Boolean:
                    if (bool.TryParse(value, out var b))
                    {
                        boolean = b;
                        return true;
                    }
                    return false;

                case AttributeDataType.Date:
                    if (DateTime.TryParse(value, out var d))
                    {
                        date = d;
                        return true;
                    }
                    return false;

                case AttributeDataType.Text:
                    return true;

                case AttributeDataType.Dropdown:
                    return true; // you'll validate options elsewhere

                default:
                    return false;
            }

        }*/

        /* public async Task<bool> SetAttributeValueAsync(int productId, int definitionId, string value)
        {
            var product = await _db.Products
                .Include(p => p.AttributeValues)
                .Include(p => p.ProductType)
                .ThenInclude(pt => pt.AttributeDefinitions)
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product is null)
                return false; //Here False

            var definition = product.ProductType.AttributeDefinitions
                .FirstOrDefault(d => d.Id == definitionId);

            if (definition is null)
                return false; //Here False

            if (definition.IsRequired && string.IsNullOrWhiteSpace(value))
                return false; //Here False

            if (!TryParseTypedValue(definition.DataType, value,
    out var number, out var boolean, out var date))
                return false;

            var existing = product.AttributeValues
                .FirstOrDefault(v => v.AttributeDefinitionId == definitionId);

            if (existing is null)
            {
                existing = new AttributeValue
                {
                    AttributeDefinitionId = definitionId,
                    Value = value,
                    ValueNumber = number,
                    ValueBoolean = boolean,
                    ValueDate = date
                };
                product.AttributeValues.Add(existing);
            }
            else
            {
                existing.Value = value;
                existing.ValueNumber = number;
                existing.ValueBoolean = boolean;
                existing.ValueDate = date;
            }

            await _db.SaveChangesAsync();
            return true;
        }*/

        public async Task<List<ProductReadDTO>> SearchProductsAsync(string query)
        {
            var q = query.ToLower();

            var results = await _db.Products.Include(p => p.ProductType)
                .ThenInclude(pt => pt.Category)
                .Where(p =>
    p.Name.ToLower().Contains(q) ||
    p.ProductType.Name.ToLower().Contains(q) ||
    p.ProductType.Category.Name.ToLower().Contains(q))
                .ToListAsync();

            if (results.Count == 0)
                return new List<ProductReadDTO>();

            var dtoList = results.Select(ProductMapper.ToReadDTO).ToList();

            return dtoList;
        }
    }
}
