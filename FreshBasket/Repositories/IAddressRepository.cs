using FreshBasket.Models;

namespace FreshBasket.Repositories
{
    public interface IAddressRepository
    {
        Task<Address?> GetByIdAsync(
            long id);

        Task<IEnumerable<Address>>
            GetAllAsync();

        Task<IEnumerable<Address>>
            GetByUserIdAsync(
                long userId);

        Task AddAsync(
            Address address);

        Task DeleteAsync(
            Address address);

        Task SaveChangesAsync();
    }
}