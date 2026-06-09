namespace FreshBasket.Dto
{
    public class CartItemResponseDto
    {
        public long CartItemId { get; set; }

        public int Quantity { get; set; }

        public double? TotalPrice { get; set; }

        public long ProductId { get; set; }
    }
}