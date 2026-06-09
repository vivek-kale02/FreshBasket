using FreshBasket.Data;
using FreshBasket.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshBasket.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<Product?> GetByIdAsync(long id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(
                    p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task AddProductAsync(
            Product product)
        {
            await _context.Products
                .AddAsync(product);
        }

        public async Task DeleteProductAsync(long id)
        {
            Product? product =
                await GetByIdAsync(id);

            if (product != null)
            {
                _context.Products
                    .Remove(product);
            }
        }
        public async Task<IEnumerable<Product>>
    GetByNameAsync(
        string keyword)
        {
            return await _context.Products
                .Where(p =>
                    p.Name.Contains(keyword))
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>>
            GetByCategoryIdAsync(
                long categoryId)
        {
            return await _context.Products
                .Where(p =>
                    p.CategoryId == categoryId)
                .ToListAsync();
        }

        public Task UpdateAsync(
            Product product)
        {
            _context.Products.Update(product);

            return Task.CompletedTask;
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}