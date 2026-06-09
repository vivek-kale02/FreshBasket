using FreshBasket.Dto;
using FreshBasket.Repositories;
using FreshBasket.Models;

namespace FreshBasket.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepo;

        public CategoryService(
            ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        // ADD CATEGORY
        public async Task<CategoryResDto>
            AddCategoryAsync(
                CategoryReqDto dto)
        {
            Category category =
                new Category
                {
                    Name = dto.Name,
                    Description = dto.Description
                };

            await _categoryRepo
                .AddCategoryAsync(category);

            await _categoryRepo
                .SaveChangesAsync();

            return new CategoryResDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }

        // GET ALL CATEGORIES
        public async Task<IEnumerable<CategoryResDto>>
            GetAllCategoriesAsync()
        {
            IEnumerable<Category> categories =
                await _categoryRepo
                    .GetAllCategoriesAsync();

            return categories.Select(c =>
                new CategoryResDto
                {
                    Id = c.Id,
                    Name = c.Name
                });
        }

        // GET CATEGORY BY ID
        public async Task<CategoryResDto>
            GetCategoryByIdAsync(
                long categoryId)
        {
            Category? category =
                await _categoryRepo
                    .GetByIdAsync(categoryId);

            if (category == null)
            {
                throw new Exception(
                    "Category not found");
            }

            return new CategoryResDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }

        // UPDATE CATEGORY
        public async Task<CategoryResDto>
            UpdateCategoryAsync(
                long categoryId,
                CategoryReqDto dto)
        {
            Category? category =
                await _categoryRepo
                    .GetByIdAsync(categoryId);

            if (category == null)
            {
                throw new Exception(
                    "Category not found");
            }

            category.Name = dto.Name;

            await _categoryRepo
                .SaveChangesAsync();

            return new CategoryResDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }

        // DELETE CATEGORY
        public async Task<string>
            DeleteCategoryAsync(
                long categoryId)
        {
            Category? category =
                await _categoryRepo
                    .GetByIdAsync(categoryId);

            if (category == null)
            {
                throw new Exception(
                    "Category not found");
            }

            await _categoryRepo
                .DeleteCategoryAsync(categoryId);

            await _categoryRepo
                .SaveChangesAsync();

            return "Category deleted successfully";
        }
    }
}