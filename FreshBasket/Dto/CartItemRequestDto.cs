using System.ComponentModel.DataAnnotations;
using FreshBasket.Models;

namespace FreshBasket.Dto
{
    public class CartItemRequestDto
    {
        [Required]
        public int Quantity { get; set; }

        public double? TotalPrice { get; set; }

        public Product? Product { get; set; }
    }
}