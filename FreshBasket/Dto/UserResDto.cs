using FreshBasket.Models;

namespace FreshBasket.Dto
{
    public class UserResDto
    {
        public long Id { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public Role? Role { get; set; }
    }
}
