using FreshBasket.Models;

namespace FreshBasket.Repositories
{
    public interface IUserRepository
    {
        // Get user by email
        Task<User?> GetByEmailAsync(string email);

        // Get user by id
        Task<User?> GetByIdAsync(long id);

        // Get all users
        Task<IEnumerable<User>> GetAllAsync();

        // Add new user
        Task AddUserAsync(User user);

        // Update existing user
        Task UpdateUserAsync(User user);

        // Delete user
        Task DeleteUserAsync(long id);

        // Check if email already exists
        Task<bool> EmailExistsAsync(string email);

        // Check if phone already exists
        Task<bool> PhoneExistsAsync(string phone);

        // Save changes to database
        Task SaveChangesAsync();
    }
}