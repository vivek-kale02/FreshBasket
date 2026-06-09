using FreshBasket.Models;

namespace FreshBasket.Repositories
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(long id);

        Task<IEnumerable<Order>>
            GetByUserIdAsync(long userId);

        Task<IEnumerable<Order>>
            GetAllAsync();

        Task AddOrderAsync(Order order);

        Task SaveChangesAsync();
    }
}