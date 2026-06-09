namespace FreshBasket.Dto
{
    public class CartResponseDto
    {
        public long Id { get; set; }

        public double TotalAmount { get; set; } = 0.0;

        public List<CartItemResponseDto> CartItems { get; set; } = new();
    }
}