using FreshBasket.Dto;

namespace FreshBasket.Service
{
    public interface IProductService
    {
        Task<ProductResDto>
            AddProductAsync(ProductReqDto dto);

        Task<IEnumerable<ProductResDto>>
            GetAllAsync();

        Task<ProductResDto>
            GetByIdAsync(long id);

        Task<string>
            DeleteAsync(long id);

        Task<IEnumerable<ProductResDto>>
    GetByNameAsync(
        string keyword);

        Task<IEnumerable<ProductResDto>>
            GetByCategoryIdAsync(
                long categoryId);

        Task<ProductResDto>
            UpdateAsync(
                long id,
                ProductReqDto dto);
    }
}