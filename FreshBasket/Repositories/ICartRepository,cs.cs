using FreshBasket.Models;

namespace FreshBasket.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetByUserIdAsync(
            long userId);

        Task AddCartAsync(
            Cart cart);

        Task SaveChangesAsync();
    }
}