using Microsoft.EntityFrameworkCore;
using PRODUCT.Application.Interfaces;
using PRODUCT.Domain.Dto;
using PRODUCT.Domain.Model;
using PRODUCT.Infrastucture;

namespace INFRASTRUCTURE.Product
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<ApiResponse<IEnumerable<dynamic>>> GetAllAsync()
        {
            try
            {
                var result = await _db.Product.ToListAsync();
                return new ApiResponse<IEnumerable<dynamic>>
                    (200, "Retrived Successfully", result);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<dynamic>>
                    (500, $"Internal Error : {ex.Message}");
            }
        }
        public async Task<ApiResponse<dynamic>> GetByIdAsync(int ProductId)
        {
            try
            {
                var result = await _db.Product.FindAsync(ProductId);
                if (result != null)
                    return new ApiResponse<dynamic>
                        (200, "Retrived Successfully", result);
                return new ApiResponse<dynamic>(404, "Not found");
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>(500, $"Internal Error : {ex.Message}");
            }
        }
        public async Task<ApiResponse<string>> AddAsync(Products products)
        {
            try
            {
                var result = await _db.Product.FirstOrDefaultAsync
                    (x => x.ProductName == products.ProductName);
                if (result != null)
                    return new ApiResponse<string>(200, "Product already listed");

                await _db.Product.AddAsync(products);
                await _db.SaveChangesAsync();
                return new ApiResponse<string>(200, "Product Added Successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<string>(500, $"Internal Error : {ex.Message}");
            }
        }
        public async Task<ApiResponse<string>> UpdateAsync(Products products)
{
    try
    {
        _db.Product.Update(products);
        await _db.SaveChangesAsync();
        return new ApiResponse<string>(200, "Product Updated Successfully");
    }
    catch (Exception ex)
    {
        return new ApiResponse<string>(500, $"Internal Error : {ex.Message}");
    }
}

        public async Task<ApiResponse<dynamic>> DeleteAsync(int ProductId)
        {
            try
            {
                var result = await _db.Product.FindAsync(ProductId);
                if (result != null)
                {
                    _db.Remove(result);
                    await _db.SaveChangesAsync();
                    return new ApiResponse<dynamic>
                        (200, "Deleted Successfully", result);
                }
                    
                return new ApiResponse<dynamic>(404, "Not found");
            }
            catch (Exception ex)
            {
                return new ApiResponse<dynamic>(500, $"Internal Error : {ex.Message}");
            }
        }
    }
}
