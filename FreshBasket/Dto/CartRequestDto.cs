using System.ComponentModel.DataAnnotations;

namespace FreshBasket.Dto
{
    public class CartRequestDto
    {
        [Required(ErrorMessage = "Product id is required")]
        public long ProductId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
    }
}