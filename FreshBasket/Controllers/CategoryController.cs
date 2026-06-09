using FreshBasket.Dto;
using FreshBasket.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshBasket.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(
            ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // ADD CATEGORY (ADMIN ONLY)
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task<ActionResult<CategoryResDto>>
            AddCategory(
                [FromBody] CategoryReqDto dto)
        {
            CategoryResDto category =
                await _categoryService
                    .AddCategoryAsync(dto);

            return StatusCode(201, category);
        }

        // GET ALL CATEGORIES (PUBLIC)
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<
            IEnumerable<CategoryResDto>>>
            GetAllCategories()
        {
            var categories =
                await _categoryService
                    .GetAllCategoriesAsync();

            return Ok(categories);
        }

        // GET CATEGORY BY ID (PUBLIC)
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryResDto>>
            GetCategoryById(
                [FromRoute] long id)
        {
            CategoryResDto category =
                await _categoryService
                    .GetCategoryByIdAsync(id);

            return Ok(category);
        }

        // UPDATE CATEGORY (ADMIN ONLY)
        [Authorize(Policy = "AdminOnly")]
        [HttpPut("{id}")]
        public async Task<ActionResult<CategoryResDto>>
            UpdateCategory(
                [FromRoute] long id,
                [FromBody] CategoryReqDto dto)
        {
            CategoryResDto category =
                await _categoryService
                    .UpdateCategoryAsync(id, dto);

            return Ok(category);
        }

        // DELETE CATEGORY (ADMIN ONLY)
        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{id}")]
        public async Task<ActionResult>
            DeleteCategory(
                [FromRoute] long id)
        {
            string message =
                await _categoryService
                    .DeleteCategoryAsync(id);

            return Ok(message);
        }
    }
}