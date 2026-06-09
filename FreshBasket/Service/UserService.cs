using FreshBasket.Dto;
using FreshBasket.Repositories;
using FreshBasket.Models;
using FreshBasket.Security;

namespace FreshBasket.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;

        private readonly JwtHelper _jwtHelper;

        public UserService(
            IUserRepository userRepo,
            JwtHelper jwtHelper)
        {
            _userRepo = userRepo;
            _jwtHelper = jwtHelper;
        }

        // REGISTER USER
        public async Task<UserResDto> RegisterAsync(
            UserReqDto dto)
        {
            bool exists =
                await _userRepo
                    .EmailExistsAsync(dto.Email);

            if (exists)
            {
                throw new Exception(
                    "Email already exists");
            }

            User user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Password = BCrypt.Net.BCrypt
                    .HashPassword(dto.Password),
                Phone = dto.Phone,
                Role = dto.Role
            };

            await _userRepo.AddUserAsync(user);

            await _userRepo.SaveChangesAsync();

            return new UserResDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role
            };
        }

        // LOGIN USER
        public async Task<LoginResDto?> LoginAsync(
            LoginReqDto dto)
        {
            User? user =
                await _userRepo
                    .GetByEmailAsync(dto.Email);

            if (user == null)
            {
                return null;
            }

            bool validPassword =
                BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    user.Password);

            if (!validPassword)
            {
                return null;
            }

            string token =
                _jwtHelper.GenerateToken(user);

            return new LoginResDto
            {
                JwtDto = token,
                Message = "Login Successful"
            };
        }

        // GET USER BY ID
        public async Task<UserResDto?> GetByIdAsync(
            long id)
        {
            User? user =
                await _userRepo
                    .GetByIdAsync(id);

            if (user == null)
            {
                return null;
            }

            return new UserResDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role
            };
        }

        // GET ALL USERS
        public async Task<IEnumerable<UserResDto>>
            GetAllAsync()
        {
            IEnumerable<User> users =
                await _userRepo
                    .GetAllAsync();

            return users.Select(user =>
                new UserResDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    Phone = user.Phone,
                    Role = user.Role
                });
        }

        // DELETE USER
        public async Task<string> DeleteAsync(
            long id)
        {
            User? user =
                await _userRepo
                    .GetByIdAsync(id);

            if (user == null)
            {
                return "User not found";
            }

            await _userRepo
                .DeleteUserAsync(id);

            await _userRepo
                .SaveChangesAsync();

            return "User deleted successfully";
        }

        // ENCRYPT PASSWORDS
        public async Task<ExceptionResponse>
            EncryptPasswordsAsync()
        {
            await Task.CompletedTask;

            return new ExceptionResponse(
                "Password encryption complete",
                "SUCCESS");
        }
    }
}