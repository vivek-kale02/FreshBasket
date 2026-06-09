using FreshBasket.Data;
using FreshBasket.Repositories;
using FreshBasket.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshBasket.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(
            AppDbContext context)
        {
            _context = context;
        }

        // Find Category By Id
        public async Task<Category?> GetByIdAsync(
            long id)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(
                    c => c.Id == id);
        }

        // Get All Categories
        public async Task<IEnumerable<Category>>
            GetAllCategoriesAsync()
        {
            return await _context.Categories
                .ToListAsync();
        }

        // Insert Category
        public async Task AddCategoryAsync(
            Category category)
        {
            await _context.Categories
                .AddAsync(category);
        }

        // Delete Category
        public async Task DeleteCategoryAsync(
            long id)
        {
            Category? category =
                await GetByIdAsync(id);

            if (category != null)
            {
                _context.Categories
                    .Remove(category);
            }
        }

        // Save Changes
        public async Task SaveChangesAsync()
        {
            await _context
                .SaveChangesAsync();
        }
    }
}