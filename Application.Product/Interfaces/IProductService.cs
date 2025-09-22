using PRODUCT.Domain.Dto;
using PRODUCT.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRODUCT.Application.Interfaces
{
    public interface IProductService
    {
        Task<ApiResponse<IEnumerable<dynamic>>> GetAllAsync();
        Task<ApiResponse<dynamic>> GetById(int ProductId);
        Task<ApiResponse<string>> AddAsync(ProductDto dto);
        Task<ApiResponse<string>> UpdateAsync(ProductDto dto, int productid);
        Task<ApiResponse<dynamic>> DeleteAsync(int ProductId);
    }
}
