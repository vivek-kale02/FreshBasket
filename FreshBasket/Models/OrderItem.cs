using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreshBasket.Models;

[Table("order_items")]
public class OrderItem : BaseEntity
{
    [Required]
    public long ProductId { get; set; }

    // Navigation Property
    public Product? Product { get; set; }

    [Required]
    public int Quantity { get; set; }

    [Column("price_at_purchase")]
    public double PriceAtPurchase { get; set; }

    // Foreign Key
    public long OrderId { get; set; }

    // Navigation Property
    public Order? Order { get; set; }
}