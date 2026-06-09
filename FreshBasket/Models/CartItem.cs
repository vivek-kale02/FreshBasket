using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreshBasket.Models;

[Table("cart_items")]
public class CartItem : BaseEntity
{
    [Required]
    public int Quantity { get; set; }

    // Total price for this cart line item
    public double TotalPrice { get; set; }

    // Foreign Key for Product
    [Required]
    public long ProductId { get; set; }

    // Navigation Property
    public required Product Product { get; set; }

    // Foreign Key for Cart
    public long CartId { get; set; }

    // Navigation Property
    public required Cart Cart { get; set; }
}