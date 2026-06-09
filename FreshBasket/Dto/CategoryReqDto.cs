using System.ComponentModel.DataAnnotations;

namespace FreshBasket.Dto
{
    public class CategoryReqDto
    {
        [Required(ErrorMessage = "Category name cannot be empty")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Description cannot be empty")]
        public required string Description { get; set; }
    }
}