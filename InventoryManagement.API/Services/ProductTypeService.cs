using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.ProductType;
using Microsoft.EntityFrameworkCore;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Interfaces;

namespace InventoryManagement.API.Services
{
    public class ProductTypeService : IProductTypeService
    {
        private readonly AppDbContext _db;
        private readonly ServiceHelpers _helpers;
        private readonly IProductTypeFactory _factory;
        private readonly IProductTypeRules _rules;
        private readonly IAttributeDefinitionFactory _attributeDefinitionFactory;
        private readonly IMessageCatalog _message;

        public ProductTypeService(AppDbContext db, ServiceHelpers helpers, 
            IProductTypeFactory factory, IProductTypeRules rules, IAttributeDefinitionFactory attributeDefinitionFactory,
            IMessageCatalog messageCatalog)
        {
            _db = db;
            _helpers = helpers;
            _factory = factory;
            _rules = rules;
            _attributeDefinitionFactory = attributeDefinitionFactory;
            _message = messageCatalog;
        }

        public async Task<ApiResponse<ProductTypeReadDTO?>> CreateProductTypeAsync(ProductTypeCreateDTO dto) 
        {
            if (await _rules.ProductTypeNameExistsAsync(dto.Name)) //Validates name uniqueness
            {
                return ApiResponse<ProductTypeReadDTO?>.Fail(_message.EntityNameExists("product type"));
            }

            if (!await _helpers.CategoryExistsAsync(dto.CategoryId)) //Validates Category existence
                return ApiResponse<ProductTypeReadDTO?>.Fail(_message.NotFound("Category"));

            var productType = _factory.Create(dto);

            _db.ProductTypes.Add(productType);
            await _db.SaveChangesAsync();

            var stock = _attributeDefinitionFactory.CreateSystemStock(productType.Id); //Creates System Stock Attribute
            //This will eventually handle all system defined attributes

            _db.AttributeDefinitions.Add(stock);

            await _db.SaveChangesAsync();

            var dtoRead = ProductTypeMapper.ToReadDTO(productType); //Maps the ProductType to a ReadDTO

            return ApiResponse<ProductTypeReadDTO?>.Ok(dtoRead);

        }

        public async Task<ApiResponse<List<ProductTypeReadDTO>>> GetAllProductTypesAsync()
        {
            var results = await _db.ProductTypes.ToListAsync();

            if (results.Count == 0) //Handles the case where no ProducTypes exist
                return ApiResponse<List<ProductTypeReadDTO>>.Fail(_message.EntityNotExists("product types"));

            var dtoRead = results.Select(ProductTypeMapper.ToReadDTO).ToList(); //Maps to List<ProductTypeReadDTO>

            return ApiResponse<List<ProductTypeReadDTO>>.Ok(dtoRead);
            
        }

        public async Task<ApiResponse<ProductTypeReadDTO?>> GetProductTypeByIdAsync(int id)
        {
            var results = await _db.ProductTypes.FirstOrDefaultAsync(pt => pt.Id == id);

            if (results == null)
                return ApiResponse<ProductTypeReadDTO?>.Fail(_message.NotFound("Product type"));

            var dtoRead = ProductTypeMapper.ToReadDTO(results);

            return ApiResponse<ProductTypeReadDTO?>.Ok(dtoRead);
        }

        public async Task<ApiResponse<ProductTypeReadDTO?>> UpdateProductTypeAsync(int id, ProductTypeUpdateDTO dto) //DTO to Entity
        {
            var updatedType = await _db.ProductTypes.FindAsync(id);

            if (updatedType is null)
            {
                return ApiResponse<ProductTypeReadDTO?>.Fail(_message.NotFound("Product type"));
            }

            if (dto.Name is not null)
            {
                if (await _rules.ProductTypeNameExistsAsync(dto.Name))
                    return ApiResponse<ProductTypeReadDTO?>.Fail(_message.EntityNameExists("product type"));

                updatedType.Name = dto.Name;
            }

            await _db.SaveChangesAsync();

            var dtoRead = ProductTypeMapper.ToReadDTO(updatedType);

            return ApiResponse<ProductTypeReadDTO?>.Ok(dtoRead);

        }

        public async Task<ApiResponse<bool>> DeleteProductTypeAsync(int id)
        {
            var productType = await _db.ProductTypes.FindAsync(id);

            if(productType is null)
            {
                return ApiResponse<bool>.Fail(_message.NotFound("Product type"));
            }

            if (await _rules.CanDeleteAsync(id))
                _db.ProductTypes.Remove(productType);

            await _db.SaveChangesAsync();

            return ApiResponse<bool>.Ok(true);
        }

    }
}
