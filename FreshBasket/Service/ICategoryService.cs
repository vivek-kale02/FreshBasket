using FreshBasket.Dto;

namespace FreshBasket.Service
{
    public interface ICategoryService
    {
        Task<CategoryResDto> AddCategoryAsync(
            CategoryReqDto dto);

        Task<IEnumerable<CategoryResDto>>
            GetAllCategoriesAsync();

        Task<CategoryResDto>
            GetCategoryByIdAsync(
                long categoryId);

        Task<CategoryResDto>
            UpdateCategoryAsync(
                long categoryId,
                CategoryReqDto dto);

        Task<string>
            DeleteCategoryAsync(
                long categoryId);
    }
}