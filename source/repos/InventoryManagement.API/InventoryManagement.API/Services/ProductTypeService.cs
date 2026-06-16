using InventoryManagement.API.Data;
using InventoryManagement.API.Domain;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs.ProductType;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    public class ProductTypeService
    {
        private readonly AppDbContext _db;
        private readonly ServiceHelpers _helpers;

        public ProductTypeService(AppDbContext db, ServiceHelpers helpers)
        {
            _db = db;
            _helpers = helpers;
        }

        public async Task<ProductType> CreateProductTypeAsync(ProductTypeCreateDTO dto)
        {
            if (await ProductTypeNameExistsAsync(dto.Name))
            {
                return null;
            }

            var productType = new ProductType
            {
                Name = dto.Name,
            };

            _db.ProductTypes.Add(productType);
            await _db.SaveChangesAsync();

            return productType;

        }

        public async Task<List<ProductType>> GetAllProductTypesAsync()
        {
            return await _db.ProductTypes.Include(t => t.AttributeDefinitions).ToListAsync();
        }

        public async Task<ProductType> GetProductTypeById(int id)
        {
            return await _db.ProductTypes.Include(t => t.AttributeDefinitions).FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<ProductType> UpdateProductTypeAsync(int id, ProductTypeUpdateDTO dto)
        {
            var updatedType = await _db.ProductTypes.FindAsync(id);

            if (updatedType is null)
            {
                return null;
            }

            if (dto.Name is not null)
            {
                if (await ProductTypeNameExistsAsync(dto.Name))
                    return null;

                updatedType.Name = dto.Name;
            }


            await _db.SaveChangesAsync();

            return updatedType;

        }

        public async Task<bool> DeleteProductTypeAsync(int id)
        {
            var productType = await _db.ProductTypes.FindAsync(id);

            if(productType is null)
            {
                return false;
            }

            _db.ProductTypes.Remove(productType);
            await _db.SaveChangesAsync();

            return true;
        }

        private async Task<bool> ProductTypeNameExistsAsync(string name)
        {
            return await _db.ProductTypes
                .AnyAsync(x => x.Name == name);
        }

    }
}
