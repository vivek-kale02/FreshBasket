using System.ComponentModel.DataAnnotations;

namespace FreshBasket.Dto
{
    public class LoginReqDto
    {
        [Required(ErrorMessage = "Email cannot be empty")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Password cannot be empty")]
        public required string Password { get; set; }
    }
}