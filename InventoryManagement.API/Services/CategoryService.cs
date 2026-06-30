using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.Categories;
using InventoryManagement.API.Updaters;
using InventoryManagement.API.Validators;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace InventoryManagement.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _db;
        private readonly ServiceHelpers _helpers;
        private readonly ICategoryFactory _factory;
        private readonly ICategoryRules _rules;
        private readonly CategoryCreateDTOValidator _validator;
        private readonly IMessageCatalog _message;
        private readonly ICategoryUpdater _updater;

        public CategoryService(AppDbContext db, ServiceHelpers helpers, ICategoryFactory factory, ICategoryRules rules,
            CategoryCreateDTOValidator createValidator, IMessageCatalog messageCatalog, ICategoryUpdater categoryUpdater)
        {
            _db = db;
            _helpers = helpers;
            _factory = factory;
            _rules = rules;
            _validator = createValidator;
            _message = messageCatalog;
            _updater = categoryUpdater;
        }
        public async Task<Result<CategoryReadDTO>> CreateAsync(CategoryCreateDTO dto)
        {
            var validation = await _validator.ValidateAsync(dto); //Validates name duplicates

            if (!validation.IsValid)
            {
                var errors = validation.Errors
            .Select(f => Error.Validation(f.ErrorCode, f.ErrorMessage))
            .ToList();

                return Result<CategoryReadDTO>.Failure(errors);
            }

            var category = _factory.Create(dto);

            _db.Categories.Add(category);
            await _db.SaveChangesAsync();

            var readDto = CategoryMapper.ToReadDTO(category); //Maps the category into a CategoryReadDTO

            return Result<CategoryReadDTO>.Success(readDto); //Then CategoryReadDTO is sends as an Result object
        }

        public async Task<Result<List<CategoryReadDTO>>> GetCategoriesAsync()
        {
            var results = await _db.Categories.ToListAsync();

            var dtoList = results.Select(CategoryMapper.ToReadDTO).ToList(); //Maps the results into a List<CategoryReadDTO>

            return Result<List<CategoryReadDTO>>.Success(dtoList); //Then returns it as a Result<List<CategoryReadDTO>>
        }

        public async Task<Result<CategoryReadDTO?>> GetCategoryByIdAsync(int id)
        {
            var result = await _db.Categories.FindAsync(id);

            if (result == null) //Validates Category by it's Id
            {
                var error = Error.NotFound("Category.NotFound", _message.NotFound("Category"));
                return Result<CategoryReadDTO?>.Failure(new List<Error> { error });
            }
            var readDto = CategoryMapper.ToReadDTO(result);

            return Result<CategoryReadDTO?>.Success(readDto);
        }

        public async Task<Result<CategoryReadDTO?>> UpdateCategoryAsync(int id, CategoryUpdateDTO dto)
        {
            var entity = await _db.Categories.FindAsync(id);

            if (entity is null)
            {
                var error = Error.NotFound("Category.NotFound", _message.NotFound("Category"));
                return Result<CategoryReadDTO?>.Failure(new List<Error> { error });
            }

            var updateResult = await _updater.ApplyUpdatesAsync(entity, dto);
            if (!updateResult.IsSuccess)
                return Result<CategoryReadDTO?>.Failure(updateResult.Errors);


            await _db.SaveChangesAsync();

            var readDto = CategoryMapper.ToReadDTO(entity);

            return Result<CategoryReadDTO?>.Success(readDto);

        }

        public async Task<Result<bool>> DeleteCategoryAsync(int id)
        {
            var entity = await _db.Categories.FindAsync(id);

            if (entity == null)
            {
                var error = Error.NotFound("Category.NotFound", _message.NotFound("Category"));
                return Result<bool>.Failure(new List<Error> { error });
            }

            if (!await _rules.CanDeleteAsync(id))
            {
                var error = Error.Conflict("Category.DeleteNotAllowed",
                    _message.HasAssignedValues("Category", "product types"));
                return Result<bool>.Failure(new List<Error> { error });
            }

            _db.Categories.Remove(entity);
            await _db.SaveChangesAsync();

            return Result<bool>.Success(true);
        }

    }
}
