using System.ComponentModel.DataAnnotations;

namespace FreshBasket.Dto
{
    public class ProductReqDto
    {
        [Required(ErrorMessage = "Product name is required")]
        public required string Name { get; set; }

        public string? Description { get; set; }

        [Range(0, double.MaxValue,
            ErrorMessage = "Price cannot be negative")]
        public double Price { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "Stock must be zero or more")]
        public int Stock { get; set; }

        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Active status should be given")]
        public bool IsActive { get; set; }

        [Required(ErrorMessage = "Category ID is mandatory")]
        public long CategoryId { get; set; }
    }
}