using FreshBasket.Models;

namespace FreshBasket.Repositories
{
    public interface ICategoryRepository
    {
        Task<Category?> GetByIdAsync(long id);

        Task<IEnumerable<Category>> GetAllCategoriesAsync();

        Task AddCategoryAsync(Category category);

        Task DeleteCategoryAsync(long id);

        Task SaveChangesAsync();
    }
}