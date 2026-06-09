using FreshBasket.Data;
using FreshBasket.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshBasket.Repositories
{
    public class OrderRepository
        : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<Order?>
            GetByIdAsync(long id)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(
                    o => o.Id == id);
        }

        public async Task<IEnumerable<Order>>
            GetByUserIdAsync(long userId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>>
            GetAllAsync()
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ToListAsync();
        }

        public async Task AddOrderAsync(
            Order order)
        {
            await _context.Orders
                .AddAsync(order);
        }

        public async Task SaveChangesAsync()
        {
            await _context
                .SaveChangesAsync();
        }
    }
}