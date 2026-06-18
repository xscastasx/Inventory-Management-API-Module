using InventoryManagement.API.Data;
using InventoryManagement.API.Exceptions;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _db;
        private readonly ServiceHelpers _helpers;
        private readonly IAttributeValueService _service;

        public ProductService(AppDbContext db, ServiceHelpers helpers, IAttributeValueService attributeValueService)
        {
            _db = db;
            _helpers = helpers;
            _service = attributeValueService;
        }

        public async Task<Product> CreateProductAsync(ProductCreateDTO dto)
        {
            // 1. Business rule: product name must be unique
            if (await ProductNameExistsAsync(dto.Name))
                throw new ConflictException("A product with this name already exists.");

            // 2. Validate DTO (throws BadRequestException if invalid)
            await _helpers.ValidateProductForCreationAsync(dto);

            using var transaction = await _db.Database.BeginTransactionAsync();

            // 3. Create product entity
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock,
                CategoryId = dto.CategoryId,
                ProductTypeId = dto.ProductTypeId
            };

            _db.Products.Add(product);
            await _db.SaveChangesAsync(); // Product gets its Id here

            // 4. Create attribute values
            var attributeValues = await _service.CreateAttributeValuesAsync(product, dto.Attributes);

            product.AttributeValues = attributeValues;

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return product;
        }


        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _db.Products.Include(p => p.Category).ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PagedResponse<Product>> GetProductsAsync(ProductQueryDTO dto) //DTO to Entity
        {
            IQueryable<Product> query = _db.Products.Include(p => p.Category);

            // Apply pipeline
            query = ApplyFilters(query, dto.Filter);
            query = ApplySorting(query, dto.Sort);

            // Count BEFORE pagination
            int totalCount = await query.CountAsync();

            // Apply pagination
            query = ApplyPagination(query, dto.Pagination);

            // Fetch items
            var items = await query.ToListAsync();

            // Build response
            return new PagedResponse<Product>
            {
                Items = items,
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
                query = query.Where(p => p.CategoryId == filter.CategoryId);
            }

            // Name filter (case-insensitive)
            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                var name = filter.Name.ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(name));
            }

            // MinStock filter
            if (filter.MinStock.HasValue)
            {
                query = query.Where(p => p.Stock >= filter.MinStock.Value);
            }

            // MaxStock filter
            if (filter.MaxStock.HasValue)
            {
                query = query.Where(p => p.Stock <= filter.MaxStock.Value);
            }

            // MinPrice filter
            if (filter.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= filter.MinPrice.Value);
            }

            // MaxPrice filter
            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);
            }

            // Global Search filter
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.ToLower();

                query = query.Where(p =>
                    p.Name.ToLower().Contains(search) ||
                    p.Category.Name.ToLower().Contains(search)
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

                case "price":
                    query = sort.SortDescending
                        ? query.OrderByDescending(p => p.Price)
                        : query.OrderBy(p => p.Price);
                    break;

                case "stock":
                    query = sort.SortDescending
                        ? query.OrderByDescending(p => p.Stock)
                        : query.OrderBy(p => p.Stock);
                    break;

                case "category":
                    query = sort.SortDescending
                        ? query.OrderByDescending(p => p.Category.Name)
                        : query.OrderBy(p => p.Category.Name);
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

        public async Task<Product?> UpdateProductAsync(int id, ProductUpdateDTO dto) //DTO to Entity
        {
            var product = await _db.Products.FindAsync(id);
            if (product is null)
                return null; //Here

            if (dto.Name is not null)
            {
                if (await ProductNameExistsAsync(dto.Name))
                    return null; //Here

                product.Name = dto.Name;
            }

            if (dto.Price is not null)
                product.Price = dto.Price.Value;

            if (dto.Stock is not null)
                product.Stock = dto.Stock.Value;

            await _db.SaveChangesAsync();

            return product;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product is null)
                return false; //Here False

            if (product.Stock > 0) //Correctly stops the user from deleting Products still on stock
                return false; //Here False

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();

            return true;
        }

        private bool TryParseTypedValue(AttributeDataType dataType, string value,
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

        }
        public async Task<bool> SetAttributeValueAsync(int productId, int definitionId, string value)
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
        }

        public async Task<List<Product>> SearchProductsAsync(string query)
        {
            return await _db.Products.Include(p => p.Category).Where(p => p.Name.Contains(query)).ToListAsync();
        }

        private async Task<bool> ProductNameExistsAsync(string name)
        {
            return await _db.Products.AnyAsync(p => p.Name == name);
        }
    }
}
