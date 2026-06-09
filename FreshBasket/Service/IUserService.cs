using FreshBasket.Dto;

namespace FreshBasket.Service
{
    public interface IUserService
    {
        // Register User
        Task<UserResDto> RegisterAsync(
            UserReqDto dto);

        // Login User
        Task<LoginResDto?> LoginAsync(
            LoginReqDto dto);

        // Get User By Id
        Task<UserResDto?> GetByIdAsync(
            long id);

        // Get All Users
        Task<IEnumerable<UserResDto>>
            GetAllAsync();

        // Delete User
        Task<string> DeleteAsync(
            long id);

        // Encrypt Existing Passwords
        Task<ExceptionResponse>
            EncryptPasswordsAsync();
    }
}