using FreshBasket.Dto;

namespace FreshBasket.Service
{
    public interface ICartService
    {
        Task<CartResponseDto>
            AddToCartAsync(
                CartRequestDto dto);

        Task<CartResponseDto>
            GetMyCartAsync();

        Task<CartResponseDto>
            RemoveCartItemAsync(
                long productId);

        Task<CartResponseDto>
            UpdateCartItemAsync(
                CartRequestDto dto);

        Task ClearCartAsync();
    }
}