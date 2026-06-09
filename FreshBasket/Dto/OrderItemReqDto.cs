using System.ComponentModel.DataAnnotations;

namespace FreshBasket.Dto
{
    public class OrderItemReqDto
    {
        [Required(ErrorMessage = "Product id is required")]
        public long ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, 100,
            ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; }
    }
}