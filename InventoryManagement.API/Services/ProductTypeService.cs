using InventoryManagement.API.Data;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs.ProductType;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    public class ProductTypeService : IProductTypeService
    {
        private readonly AppDbContext _db;
        private readonly ServiceHelpers _helpers;

        public ProductTypeService(AppDbContext db, ServiceHelpers helpers)
        {
            _db = db;
            _helpers = helpers;
        }

        public async Task<ProductType> CreateProductTypeAsync(ProductTypeCreateDTO dto) //DTO to Entity
        {
            if (await ProductTypeNameExistsAsync(dto.Name))
            {
                return null; //Here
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

        public async Task<ProductType> GetProductTypeByIdAsync(int id)
        {
            return await _db.ProductTypes.Include(t => t.AttributeDefinitions).FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<ProductType> UpdateProductTypeAsync(int id, ProductTypeUpdateDTO dto) //DTO to Entity
        {
            var updatedType = await _db.ProductTypes.FindAsync(id);

            if (updatedType is null)
            {
                return null; //Here
            }

            if (dto.Name is not null)
            {
                if (await ProductTypeNameExistsAsync(dto.Name))
                    return null; //Here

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
                return false; //Here False
            }

            _db.ProductTypes.Remove(productType); //Should not delete Products with stock even when the ProductType is deleted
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
