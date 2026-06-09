using FreshBasket.Dto;
using FreshBasket.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshBasket.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController
        : ControllerBase
    {
        private readonly IProductService
            _productService;

        public ProductController(
            IProductService productService)
        {
            _productService =
                productService;
        }

        // ADMIN ONLY
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task<ActionResult<ProductResDto>>
            AddProduct(
                [FromBody]
                ProductReqDto dto)
        {
            ProductResDto product =
                await _productService
                    .AddProductAsync(dto);

            return StatusCode(
                201,
                product);
        }

        // PUBLIC
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult>
            GetAll()
        {
            return Ok(
                await _productService
                    .GetAllAsync());
        }

        // PUBLIC
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult>
            GetById(long id)
        {
            return Ok(
                await _productService
                    .GetByIdAsync(id));
        }

        // ADMIN ONLY
        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{id}")]
        public async Task<ActionResult>
            Delete(long id)
        {
            return Ok(
                await _productService
                    .DeleteAsync(id));
        }

        [HttpGet("byName")]
        public async Task<ActionResult>
    GetByName(
        [FromQuery]
        string keyword)
        {
            return Ok(
                await _productService
                    .GetByNameAsync(
                        keyword));
        }

        [HttpGet("byCategoryId/{categoryId}")]
        public async Task<ActionResult>
    GetByCategory(
        long categoryId)
        {
            return Ok(
                await _productService
                    .GetByCategoryIdAsync(
                        categoryId));
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPut("{id}")]
        public async Task<ActionResult>
    Update(
        long id,
        ProductReqDto dto)
        {
            return Ok(
                await _productService
                    .UpdateAsync(
                        id,
                        dto));
        }
    }
}