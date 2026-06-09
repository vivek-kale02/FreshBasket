using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreshBasket.Models;

[Table("category")]
public class Category : BaseEntity
{
    [Required(ErrorMessage = "category name cannot be empty")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "description cannot be empty")]
    public required string Description { get; set; }

    // One Category -> Many Products
    public List<Product> Products { get; set; } = new();
}