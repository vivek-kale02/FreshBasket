namespace FreshBasket.Dto
{
    public class PaymentResponseDto
    {
        public string? RazorpayOrderId { get; set; }

        public long Amount { get; set; }

        public string? Currency { get; set; }
    }
}