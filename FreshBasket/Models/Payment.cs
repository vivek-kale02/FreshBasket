using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreshBasket.Models;

[Table("payments")]
public class Payment : BaseEntity
{
    [Required]
    public long OrderId { get; set; }

    // Navigation Property
    public Order? Order { get; set; }

    [Required]
    public long Amount { get; set; }

    [Required]
    public required string Currency { get; set; }

    [Column("razorpay_order_id")]
    public string? RazorpayOrderId { get; set; }

    [Column("razorpay_payment_id")]
    public string? RazorpayPaymentId { get; set; }

    [Column("razorpay_signature")]
    public string? RazorpaySignature { get; set; }

    [Required]
    public PaymentStatus Status { get; set; }

    public PaymentMethod? Method { get; set; }

    [Column("payment_date")]
    public DateTime? PaymentDate { get; set; }
}