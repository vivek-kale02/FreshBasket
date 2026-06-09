using System.ComponentModel.DataAnnotations.Schema;

namespace FreshBasket.Models;

[Table("cart")]
public class Cart : BaseEntity
{
    public double TotalAmount { get; set; } = 0.0;

    // One-to-One Relationship
    public long UserId { get; set; }

    public required User User { get; set; }

    // One-to-Many Relationship
    public List<CartItem> CartItems { get; set; } = new();
}