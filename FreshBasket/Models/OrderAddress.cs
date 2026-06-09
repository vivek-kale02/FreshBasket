using System.ComponentModel.DataAnnotations;

namespace FreshBasket.Models;

public class OrderAddress
{
    [Required]
    [MaxLength(200)]
    public required string AddressLine { get; set; }

    [Required]
    [MaxLength(50)]
    public required string City { get; set; }

    [Required]
    [MaxLength(50)]
    public required string State { get; set; }

    [Required]
    [MaxLength(10)]
    public required string Pincode { get; set; }

    [Required]
    [MaxLength(50)]
    public required string Country { get; set; }
}