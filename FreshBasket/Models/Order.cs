using System.ComponentModel.DataAnnotations.Schema;

namespace FreshBasket.Models;

[Table("orders")]
public class Order : BaseEntity
{
    [Column("order_date")]
    public DateTime OrderDate { get; set; }

    [Column("total_amount")]
    public double TotalAmount { get; set; }

    public OrderStatus Status { get; set; }

    // One Order -> Many OrderItems
    public List<OrderItem> OrderItems { get; set; } = new();

    // Many Orders -> One User
    public long UserId { get; set; }

    public required User User { get; set; }

    [Column("is_paid")]
    public bool IsPaid { get; set; } = false;

    [Column("payment_transaction_id")]
    public string? PaymentTransactionId { get; set; }

    // Embedded / Owned Type
    public required OrderAddress ShippingAddress { get; set; }

    // One Order -> One Payment
    public Payment? Payment { get; set; }
}