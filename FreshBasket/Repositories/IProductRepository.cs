using FreshBasket.Models;

namespace FreshBasket.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(long id);

        Task<IEnumerable<Product>> GetAllAsync();

        Task AddProductAsync(Product product);

        Task DeleteProductAsync(long id);

        Task<IEnumerable<Product>>GetByNameAsync(string keyword);

        Task<IEnumerable<Product>>
            GetByCategoryIdAsync(
                long categoryId);

        Task UpdateAsync(
            Product product);

        

        Task SaveChangesAsync();
    }
}