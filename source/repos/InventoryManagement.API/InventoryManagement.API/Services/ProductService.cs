using InventoryManagement.API.Domain;
using InventoryManagement.API.Data;
using InventoryManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    public class ProductService
    {
        private readonly AppDbContext _db;
        private readonly ServiceHelpers _helpers;

        public ProductService(AppDbContext db, ServiceHelpers helpers)
        {
            _db = db;
            _helpers = helpers;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _db.Products.Include(p => p.Category).ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PagedResponse<Product>> GetProductsAsync(ProductQueryDTO dto)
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

        private IQueryable<Product> ApplyFilters(IQueryable<Product> query, ProductFilterDTO filter)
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

        private IQueryable<Product> ApplySorting(IQueryable<Product> query, ProductSortDTO sort)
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

        private IQueryable<Product> ApplyPagination(IQueryable<Product> query, PaginationDTO pagination)
        {
            if (pagination is null)
                return query;

            int page = pagination.Page < 1 ? 1 : pagination.Page;
            int pageSize = pagination.PageSize < 1 ? 20 : pagination.PageSize;

            int skip = (page - 1) * pageSize;

            query = query.Skip(skip).Take(pageSize);

            return query;
        }

        public async Task<Product?> CreateProductAsync(ProductCreateDTO dto)
        {
            if (await ProductNameExistsAsync(dto.Name))
            {
                return null;
            }

            if (!await _helpers.CategoryExistsAsync(dto.CategoryId))
            {
                return null;
            }

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock,
                CategoryId = dto.CategoryId
            };

            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            return product;
        }

        public async Task<Product?> UpdateProductAsync(int id, ProductUpdateDTO dto)
        {
            var product = await _db.Products.FindAsync(id);
            if (product is null)
                return null;

            if (dto.Name is not null)
            {
                if (await ProductNameExistsAsync(dto.Name))
                    return null;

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
                return false;

            if (product.Stock > 0)
                return false;

            _db.Products.Remove(product);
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
