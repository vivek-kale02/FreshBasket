using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreshBasket.Models;

[Table("addresses")]
public class Address : BaseEntity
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

    public bool IsDefault { get; set; }

    // Foreign Key
    public long UserId { get; set; }

    // Navigation Property
    public required User User { get; set; }
}