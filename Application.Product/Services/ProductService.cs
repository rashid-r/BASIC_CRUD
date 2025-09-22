using AutoMapper;
using PRODUCT.Application.Interfaces;
using PRODUCT.Domain.Dto;
using PRODUCT.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRODUCT.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;
        public ProductService(IProductRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ApiResponse<IEnumerable<dynamic>>> GetAllAsync()
        {
            var products = await _repository.GetAllAsync();
            return products;
        }
        public async Task<ApiResponse<dynamic>> GetById(int ProductId)
        {
            var product = await _repository.GetByIdAsync(ProductId);
            return product;
        }
        public async Task<ApiResponse<string>> AddAsync(ProductDto dto)
        {
            var map = _mapper.Map<Products>(dto);
            var add = await _repository.AddAsync(map);
            return add;
        }
        public async Task<ApiResponse<string>> UpdateAsync(ProductDto dto,int productid)
        {
            var result1 = await _repository.GetByIdAsync(productid);
            if (result1.Data == null)
                return new ApiResponse<string>(404, "Id Not found");

            var result = result1.Data;

            result.ProductName = dto.ProductName;
            result.ProductPrize = dto.ProductPrize;
            result.ProductQuantity = dto.ProductQuantity;
            
            var update = await _repository.UpdateAsync(result);
            return update;
        }
        public async Task<ApiResponse<dynamic>> DeleteAsync(int ProductId)
        {
            var result = await _repository.DeleteAsync(ProductId);
            return result;
        }
    }
}
