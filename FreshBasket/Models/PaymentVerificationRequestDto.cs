using System.ComponentModel.DataAnnotations;

namespace FreshBasket.Dto
{
    public class PaymentVerificationRequestDto
    {
        [Required(ErrorMessage = "Razorpay order id is required")]
        public required string RazorpayOrderId { get; set; }

        [Required(ErrorMessage = "Razorpay payment id is required")]
        public required string RazorpayPaymentId { get; set; }

        [Required(ErrorMessage = "Razorpay signature is required")]
        public required string RazorpaySignature { get; set; }
    }
}