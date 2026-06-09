using System.ComponentModel.DataAnnotations;

namespace FreshBasket.Dto
{
    public class AddressRequestDto
    {
        [Required(ErrorMessage = "Address line is required")]
        public required string AddressLine { get; set; }

        [Required(ErrorMessage = "City is required")]
        public required string City { get; set; }

        [Required(ErrorMessage = "State is required")]
        public required string State { get; set; }

        [Required(ErrorMessage = "Pincode is required")]
        [RegularExpression(@"^[0-9]{5,10}$",
            ErrorMessage = "Invalid pincode format")]
        public required string Pincode { get; set; }

        [Required(ErrorMessage = "Country is required")]
        public required string Country { get; set; }

        public bool IsDefault { get; set; }
    }
}