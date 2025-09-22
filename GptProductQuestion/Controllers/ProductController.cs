using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRODUCT.Application.Interfaces;
using PRODUCT.Domain.Dto;
using PRODUCT.Domain.Model;

namespace GptProductQuestion.API.Controllers
{
    [Route("api/Product")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;
        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return StatusCode(result.StatusCode, result);
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int ProductId)
        {
            var result = await _service.GetById(ProductId);
            return StatusCode(result.StatusCode, result);
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromForm]ProductDto dto)
        {
            var result = await _service.AddAsync(dto);
            return StatusCode(result.StatusCode, result);
        }
        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromForm]ProductDto dto,int productid)
        {
            var result = await _service.UpdateAsync(dto,productid);
            return StatusCode(result.StatusCode, result);
        }
        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(int ProductId)
        {
            var result = await _service.DeleteAsync(ProductId);
            return StatusCode(result.StatusCode, result);
        }
    }
}
