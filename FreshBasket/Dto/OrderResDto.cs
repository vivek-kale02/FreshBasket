namespace FreshBasket.Dto
{
    public class OrderResDto
    {
        public long OrderId { get; set; }

        public DateTime OrderDate { get; set; }

        public string? Status { get; set; }

        public double TotalAmount { get; set; }

        public PaymentResponseDto? Payment { get; set; }

        public List<OrderItemResDto> Items { get; set; } = new();
    }
}