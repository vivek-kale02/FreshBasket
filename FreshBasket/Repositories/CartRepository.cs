using FreshBasket.Data;
using FreshBasket.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshBasket.Repositories
{
    public class CartRepository
        : ICartRepository
    {
        private readonly AppDbContext _context;

        public CartRepository(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<Cart?>
            GetByUserIdAsync(
                long userId)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(
                    c => c.UserId == userId);
        }

        public async Task AddCartAsync(
            Cart cart)
        {
            await _context.Carts
                .AddAsync(cart);
        }

        public async Task SaveChangesAsync()
        {
            await _context
                .SaveChangesAsync();
        }
    }
}