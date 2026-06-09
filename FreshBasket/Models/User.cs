using FreshBasket.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Net;

namespace FreshBasket.Models;

[Table("users")]
public class User : BaseEntity
{
    [Column("first_name")]
    [MaxLength(30)]
    public required string FirstName { get; set; }

    [Column("last_name")]
    [MaxLength(40)]
    public required string LastName { get; set; }

    [Required]
    [MaxLength(50)]
    public required string Email { get; set; }

    [Required]
    [MaxLength(300)]
    public required string Password { get; set; }

    [MaxLength(14)]
    public required string Phone { get; set; }

    public Role? Role { get; set; }

    // Navigation Property
    public List<Address> Addresses { get; set; } = new();
}