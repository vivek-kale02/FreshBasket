using System.Security.Claims;

namespace FreshBasket.Security
{
    public class CurrentUserService
    {
        private readonly IHttpContextAccessor
            _httpContextAccessor;

        public CurrentUserService(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor =
                httpContextAccessor;
        }

        public long GetCurrentUserId()
        {
            string? userId =
                _httpContextAccessor
                    .HttpContext?
                    .User
                    .FindFirst("userId")
                    ?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                throw new Exception(
                    "User not authenticated");
            }

            return long.Parse(userId);
        }
    }
}