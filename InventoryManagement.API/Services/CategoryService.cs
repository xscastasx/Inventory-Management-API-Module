#region Using
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Interfaces.Categories;
using InventoryManagement.API.Mappers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.Categories;
using InventoryManagement.API.Validators;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
#endregion

namespace InventoryManagement.API.Services
{
    public class CategoryService : BaseService, ICategoryService
    {
        #region Fields
        private readonly ICategoryFactory _factory;
        private readonly ICategoryRules _rules;
        private readonly CategoryCreateDTOValidator _validator;
        private readonly ICategoryUpdater _updater;
        #endregion

        #region Constructor
        public CategoryService(AppDbContext db, ICategoryFactory factory, ICategoryRules rules,
            CategoryCreateDTOValidator createValidator, IMessageCatalog messageCatalog, ICategoryUpdater categoryUpdater,
            ServiceHelpers helper)
            : base(db, messageCatalog, helper)
        {
            _factory = factory;
            _rules = rules;
            _validator = createValidator;
            _updater = categoryUpdater;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Method for creating a Category
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>Result.CategoryReadDTO</returns>
        public async Task<Result<CategoryReadDTO>> CreateAsync(CategoryCreateDTO dto)
        {
            var validation = await _validator.ValidateAsync(dto); //Validates the DTO

            if (!validation.IsValid)
                return _helper.ValidationFailureFromFluent<CategoryReadDTO>(validation);

            var category = _factory.Create(dto);

            await AddAsync(category);
            await SaveAsync();

            var readDto = CategoryMapper.ToReadDTO(category); //Maps the category into a CategoryReadDTO

            return Result<CategoryReadDTO>.Success(readDto); //Then CategoryReadDTO is sends as a Result object
        }

        /// <summary>
        /// Method for getting all the Categories
        /// </summary>
        /// <returns>Result.List.CategoryReadDTO</returns>
        public async Task<Result<List<CategoryReadDTO>>> GetCategoriesAsync()
        {
            var results = await base._db.Categories.ToListAsync();

            var dtoList = results.Select(CategoryMapper.ToReadDTO).ToList(); //Maps the results into a List<CategoryReadDTO>

            return Result<List<CategoryReadDTO>>.Success(dtoList); //Then returns it as a Result<List<CategoryReadDTO>>
        }

        /// <summary>
        /// Method that gets a category by it's ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Result<CategoryReadDTO?>> GetCategoryByIdAsync(int id)
        {
            var result = await FindOrNotFoundAsync<Category>(id);

            if (!result.IsSuccess)
                return Result<CategoryReadDTO?>.Failure(result.Errors);

            var readDto = CategoryMapper.ToReadDTO(result.Value);

            return Result<CategoryReadDTO?>.Success(readDto);
        }

        /// <summary>
        /// Method for updating a category
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<Result<CategoryReadDTO?>> UpdateCategoryAsync(int id, CategoryUpdateDTO dto)
        {
            var entity = await FindOrNotFoundAsync<Category>(id);

            if (entity is null)
            {
                return NotFound<CategoryReadDTO?>("Category");
                return Result<CategoryReadDTO?>.Failure(entity.Errors);
            }

            var category = entity.Value;

            var updateResult = await _updater.ApplyUpdatesAsync(category, dto);
            if (!updateResult.IsSuccess)
                return Result<CategoryReadDTO?>.Failure(updateResult.Errors);


            await SaveAsync();

            var readDto = CategoryMapper.ToReadDTO(category);

            return Result<CategoryReadDTO?>.Success(readDto);

        }

        public async Task<Result<bool>> DeleteCategoryAsync(int id)
        {
            var entity = await FindOrNotFoundAsync<Category>(id);

            if (!entity.IsSuccess)
                return Result<bool>.Failure(entity.Errors);

            if (!await _rules.CanDeleteAsync(id))
                return BusinessRule<bool>("Category.DeleteNotAllowed", _message.HasAssignedValues("Category", "product types"));
           

            base._db.Categories.Remove(entity.Value);
            await SaveAsync();

            return Result<bool>.Success(true);
        }
        #endregion

    }
}
