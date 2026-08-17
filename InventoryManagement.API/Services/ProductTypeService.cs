using InventoryManagement.API.Configuration;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Attributes;
using InventoryManagement.API.Models.DTOs.ProductType;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    public class ProductTypeService : BaseService, IProductTypeService
    {
        private readonly AppDbContext _db;
        private readonly IProductTypeFactory _factory;
        private readonly IProductTypeRules _rules;
        private readonly IAttributeDefinitionFactory _attributeDefinitionFactory;
        private readonly IMessageCatalog _message;
        private readonly ProductTypeCreateDTOValidator _validator;
        private readonly IProductTypeUpdater _updater;
        private readonly ServiceHelpers _helper;

        public ProductTypeService(AppDbContext db,
            IProductTypeFactory factory, IProductTypeRules rules, IAttributeDefinitionFactory attributeDefinitionFactory,
            IMessageCatalog messageCatalog, ProductTypeCreateDTOValidator validator, IProductTypeUpdater updater, ServiceHelpers helper)
            : base(db, messageCatalog, helper)
        {
            _db = db;
            _factory = factory;
            _rules = rules;
            _attributeDefinitionFactory = attributeDefinitionFactory;
            _message = messageCatalog;
            _validator = validator;
            _updater = updater;
            _helper = helper;
        }

        public async Task<Result<ProductTypeReadDTO?>> CreateProductTypeAsync(ProductTypeCreateDTO dto) 
        {
            var validation = await _validator.ValidateAsync(dto);

            if (!validation.IsValid)
                return _helper.ValidationFailureFromFluent<ProductTypeReadDTO?>(validation);

            var productType = _factory.Create(dto);

            await AddAsync(productType);
            await SaveAsync();

            var stock = _attributeDefinitionFactory.CreateSystemStock(productType.Id); //Creates System Stock Attribute
            //This will eventually handle all system defined attributes

            await AddAsync(stock);
            await SaveAsync();

            var dtoRead = ProductTypeMapper.ToReadDTO(productType); //Maps the ProductType to a ReadDTO

            return Result<ProductTypeReadDTO?>.Success(dtoRead);

        }

        public async Task<Result<List<ProductTypeReadDTO>>> GetAllProductTypesAsync()
        {
            var results = await _db.ProductTypes.Include(pt => pt.Category).ToListAsync();

            var dtoRead = results.Select(ProductTypeMapper.ToReadDTO).ToList(); //Maps to List<ProductTypeReadDTO>

            return Result<List<ProductTypeReadDTO>>.Success(dtoRead);
            
        }

        public async Task<Result<ProductTypeReadDTO?>> GetProductTypeByIdAsync(int id)
        {
            var results = await FindOrNotFoundAsync<ProductType>(id);

            if (!results.IsSuccess)
                return Result<ProductTypeReadDTO?>.Failure(results.Errors);

            var dtoRead = ProductTypeMapper.ToReadDTO(results.Value);
            return Result<ProductTypeReadDTO?>.Success(dtoRead);
        }

        public async Task<Result<ProductTypeReadDTO?>> UpdateProductTypeAsync(int id, ProductTypeUpdateDTO dto) //DTO to Entity
        {
            var entity = await FindOrNotFoundAsync<ProductType>(id);

            if (!entity.IsSuccess)
                return Result<ProductTypeReadDTO?>.Failure(entity.Errors);

            var productType = entity.Value;

            var updateResult = await _updater.ApplyUpdatesAsync(productType, dto);
            if (!updateResult.IsSuccess)
                return Result<ProductTypeReadDTO?>.Failure(updateResult.Errors);

            await SaveAsync();

            var dtoRead = ProductTypeMapper.ToReadDTO(productType);

            return Result<ProductTypeReadDTO?>.Success(dtoRead);

        }

        public async Task<Result<bool>> DeleteProductTypeAsync(int id)
        {
            var entity = await FindOrNotFoundAsync<ProductType>(id);

            if (!entity.IsSuccess)
                return Result<bool>.Failure(entity.Errors);

            if (!await _rules.CanDeleteAsync(id))
            return BusinessRule<bool>("ProductType.DeleteNotAllowed",
                _message.HasAssignedValues("Product type", "products"));

            _db.ProductTypes.Remove(entity.Value);
            await SaveAsync();

            return Result<bool>.Success(true);
        }

    }
}
