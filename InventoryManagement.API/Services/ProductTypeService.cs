using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.ProductType;
using Microsoft.EntityFrameworkCore;
using InventoryManagement.API.Mappers;

namespace InventoryManagement.API.Services
{
    public class ProductTypeService : IProductTypeService
    {
        private readonly AppDbContext _db;
        private readonly ServiceHelpers _helpers;
        private readonly IProductTypeFactory _factory;
        private readonly IProductTypeRules _rules;
        private readonly IAttributeDefinitionFactory _attributeDefinitionFactory;

        public ProductTypeService(AppDbContext db, ServiceHelpers helpers, 
            IProductTypeFactory factory, IProductTypeRules rules, IAttributeDefinitionFactory attributeDefinitionFactory)
        {
            _db = db;
            _helpers = helpers;
            _factory = factory;
            _rules = rules;
            _attributeDefinitionFactory = attributeDefinitionFactory;
        }

        public async Task<ApiResponse<ProductTypeReadDTO>> CreateProductTypeAsync(ProductTypeCreateDTO dto) //DTO to Entity
        {
            if (await ProductTypeNameExistsAsync(dto.Name))
            {
                return ApiResponse<ProductTypeReadDTO>.Fail("A product type with that name already exists."); //Here
            }

            if (!await _helpers.CategoryExistsAsync(dto.CategoryId))
                return ApiResponse<ProductTypeReadDTO>.Fail("Category not found.");

            var productType = _factory.Create(dto);

            _db.ProductTypes.Add(productType);
            await _db.SaveChangesAsync();

            var stock = _attributeDefinitionFactory.CreateSystemStock(productType.Id);
            _db.AttributeDefinitions.Add(stock);

            await _db.SaveChangesAsync();

            var dtoRead = ProductTypeMapper.ToReadDTO(productType);

            return ApiResponse<ProductTypeReadDTO>.Ok(dtoRead);

        }

        public async Task<ApiResponse<List<ProductTypeReadDTO>>> GetAllProductTypesAsync()
        {
            var results = await _db.ProductTypes.ToListAsync();

            if (results.Count == 0)
                return ApiResponse<List<ProductTypeReadDTO>>.Fail("No product types found.");

            var dtoRead = results.Select(ProductTypeMapper.ToReadDTO).ToList();

            return ApiResponse<List<ProductTypeReadDTO>>.Ok(dtoRead);
            
        }

        public async Task<ApiResponse<ProductTypeReadDTO>> GetProductTypeByIdAsync(int id)
        {
            var results = await _db.ProductTypes.FirstOrDefaultAsync(pt => pt.Id == id);

            if (results == null)
                return ApiResponse<ProductTypeReadDTO>.Fail("Product type not found.");

            var dtoRead = ProductTypeMapper.ToReadDTO(results);

            return ApiResponse<ProductTypeReadDTO>.Ok(dtoRead);
        }

        public async Task<ApiResponse<ProductTypeReadDTO>> UpdateProductTypeAsync(int id, ProductTypeUpdateDTO dto) //DTO to Entity
        {
            var updatedType = await _db.ProductTypes.FindAsync(id);

            if (updatedType is null)
            {
                return ApiResponse<ProductTypeReadDTO>.Fail("Product type not found.");
            }

            if (dto.Name is not null)
            {
                if (await ProductTypeNameExistsAsync(dto.Name))
                    return ApiResponse<ProductTypeReadDTO>.Fail("A product type with that name already exists.");

                updatedType.Name = dto.Name;
            }

            await _db.SaveChangesAsync();

            var dtoRead = ProductTypeMapper.ToReadDTO(updatedType);

            return ApiResponse<ProductTypeReadDTO>.Ok(dtoRead);

        }

        public async Task<ApiResponse<bool>> DeleteProductTypeAsync(int id)
        {
            var productType = await _db.ProductTypes.FindAsync(id);

            if(productType is null)
            {
                return ApiResponse<bool>.Fail("Product type not found."); //Here False
            }

            if (await _rules.CanDeleteAsync(id))
                _db.ProductTypes.Remove(productType);

            await _db.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true);
        }

        private async Task<bool> ProductTypeNameExistsAsync(string name)
        {
            return await _db.ProductTypes
                .AnyAsync(x => x.Name == name);
        }

    }
}
