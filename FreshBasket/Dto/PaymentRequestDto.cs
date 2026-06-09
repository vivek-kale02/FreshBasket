using System.ComponentModel.DataAnnotations;

namespace FreshBasket.Dto
{
    public class PaymentRequestDto
    {
        [Required(ErrorMessage = "Order id is required")]
        public long OrderId { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        public double Amount { get; set; }
    }
}