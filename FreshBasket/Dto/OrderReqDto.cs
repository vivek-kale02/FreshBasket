using System.ComponentModel.DataAnnotations;

namespace FreshBasket.Dto
{
    public class OrderReqDto
    {
        [Required(ErrorMessage = "Address id is required")]
        public long AddressId { get; set; }
    }
}