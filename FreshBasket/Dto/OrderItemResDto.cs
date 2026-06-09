namespace FreshBasket.Dto
{
    public class OrderItemResDto
    {
        public long ProductId { get; set; }

        public string? ProductName { get; set; }

        public int Quantity { get; set; }

        public double PriceAtPurchase { get; set; }

        public double SubTotal { get; set; }
    }
}