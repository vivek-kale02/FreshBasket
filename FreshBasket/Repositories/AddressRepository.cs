using FreshBasket.Data;
using FreshBasket.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshBasket.Repositories
{
    public class AddressRepository
        : IAddressRepository
    {
        private readonly AppDbContext
            _context;

        public AddressRepository(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<Address?>
            GetByIdAsync(
                long id)
        {
            return await _context
                .Addresses
                .FirstOrDefaultAsync(
                    a => a.Id == id);
        }

        public async Task<
            IEnumerable<Address>>
            GetAllAsync()
        {
            return await _context
                .Addresses
                .ToListAsync();
        }

        public async Task AddAsync(
            Address address)
        {
            await _context
                .Addresses
                .AddAsync(address);
        }

        public Task DeleteAsync(
            Address address)
        {
            _context
                .Addresses
                .Remove(address);

            return Task.CompletedTask;
        }
        public async Task<IEnumerable<Address>>
    GetByUserIdAsync(long userId)
        {
            return await _context
                .Addresses
                .Where(a => a.UserId == userId)
                .ToListAsync();
        }

        public async Task
            SaveChangesAsync()
        {
            await _context
                .SaveChangesAsync();
        }
    }
}