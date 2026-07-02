using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.ProductType;
using Microsoft.EntityFrameworkCore;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Interfaces.ProductTypes;
using InventoryManagement.API.Interfaces.AttributeDefinitions;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;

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
        private readonly ProductTypeCreateDTOValidator _validator;
        private readonly IProductTypeUpdater _updater;

        public ProductTypeService(AppDbContext db, ServiceHelpers helpers, 
            IProductTypeFactory factory, IProductTypeRules rules, IAttributeDefinitionFactory attributeDefinitionFactory,
            IMessageCatalog messageCatalog, ProductTypeCreateDTOValidator validator, IProductTypeUpdater updater)
        {
            _db = db;
            _helpers = helpers;
            _factory = factory;
            _rules = rules;
            _attributeDefinitionFactory = attributeDefinitionFactory;
            _message = messageCatalog;
            _validator = validator;
            _updater = updater;
        }

        public async Task<Result<ProductTypeReadDTO?>> CreateProductTypeAsync(ProductTypeCreateDTO dto) 
        {
            var validation = await _validator.ValidateAsync(dto);

            if (!validation.IsValid)
            {
                var errors = validation.Errors
            .Select(f => Error.Validation(f.ErrorCode, f.ErrorMessage))
            .ToList();
                return Result<ProductTypeReadDTO?>.Failure(errors);
            }

            var productType = _factory.Create(dto);

            _db.ProductTypes.Add(productType);
            await _db.SaveChangesAsync();

            var stock = _attributeDefinitionFactory.CreateSystemStock(productType.Id); //Creates System Stock Attribute
            //This will eventually handle all system defined attributes

            _db.AttributeDefinitions.Add(stock);

            await _db.SaveChangesAsync();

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
            var results = await _db.ProductTypes.FindAsync(id);

            if (results == null)
            {
                var error = Error.NotFound("ProductType.NotFound", _message.NotFound("Product type"));
                return Result<ProductTypeReadDTO?>.Failure(new List<Error> { error });
            }
            var dtoRead = ProductTypeMapper.ToReadDTO(results);

            return Result<ProductTypeReadDTO?>.Success(dtoRead);
        }

        public async Task<Result<ProductTypeReadDTO?>> UpdateProductTypeAsync(int id, ProductTypeUpdateDTO dto) //DTO to Entity
        {
            var entity = await _db.ProductTypes.FindAsync(id);

            if (entity == null)
            {
                var error = Error.NotFound("ProductType.NotFound", _message.NotFound("Product type"));
                return Result<ProductTypeReadDTO?>.Failure(new List<Error> { error });
            }
            
            var updateResult = await _updater.ApplyUpdatesAsync(entity, dto);
            if (!updateResult.IsSuccess)
                return Result<ProductTypeReadDTO?>.Failure(updateResult.Errors);

            await _db.SaveChangesAsync();

            var dtoRead = ProductTypeMapper.ToReadDTO(entity);

            return Result<ProductTypeReadDTO?>.Success(dtoRead);

        }

        public async Task<Result<bool>> DeleteProductTypeAsync(int id)
        {
            var entity = await _db.ProductTypes.FindAsync(id);

            if (entity == null)
            {
                var error = Error.NotFound("ProductType.NotFound", _message.NotFound("ProductType"));
                return Result<bool>.Failure(new List<Error> { error });
            }

            if (!await _rules.CanDeleteAsync(id))
            {
                var error = Error.Conflict("ProductType.DeleteNotAllowed",
                    _message.HasAssignedValues("Product type", "products"));
                return Result<bool>.Failure(new List<Error> { error });
            }


            _db.ProductTypes.Remove(entity);
            await _db.SaveChangesAsync();

            return Result<bool>.Success(true);
        }

    }
}
