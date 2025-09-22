using PRODUCT.Domain.Dto;
using PRODUCT.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRODUCT.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<ApiResponse<IEnumerable<dynamic>>> GetAllAsync();
        Task<ApiResponse<dynamic>> GetByIdAsync(int ProductId);
        Task<ApiResponse<string>> AddAsync(Products products);
        Task<ApiResponse<string>> UpdateAsync(Products products);
        Task<ApiResponse<dynamic>> DeleteAsync(int ProductId);

    }
}
