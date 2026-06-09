using System.ComponentModel.DataAnnotations;
using FreshBasket.Models;

namespace FreshBasket.Dto
{
    public class UserReqDto
    {
        [Required(ErrorMessage = "Name cannot be blank")]
        public required string FirstName { get; set; }

        [Required(ErrorMessage = "LastName cannot be blank")]
        public required string LastName { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Password cannot be empty")]
        public required string Password { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^[6-9]\d{9}$",
            ErrorMessage = "Invalid mobile number")]
        public required string Phone { get; set; }

        public Role? Role { get; set; }
    }
}