using FreshBasket.Data;
using FreshBasket.Repositories;
using FreshBasket.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshBasket.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        // Find user by email
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        // Find user by id
        public async Task<User?> GetByIdAsync(long id)
        {
            return await _context.Users
                .FindAsync(id);
        }

        // Get all users
        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users
                .ToListAsync();
        }

        // Add new user
        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        // Update existing user
        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);

            await Task.CompletedTask;
        }

        // Delete user
        public async Task DeleteUserAsync(long id)
        {
            var user = await GetByIdAsync(id);

            if (user != null)
            {
                _context.Users.Remove(user);
            }
        }

        // Check email exists
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email);
        }

        // Check phone exists
        public async Task<bool> PhoneExistsAsync(string phone)
        {
            return await _context.Users
                .AnyAsync(u => u.Phone == phone);
        }

        // Save all changes
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}