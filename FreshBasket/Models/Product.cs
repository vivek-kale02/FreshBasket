using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FreshBasket.Models;

[Table("products")]
public class Product : BaseEntity
{
    [Required]
    [Column("product_name")]
    public required string Name { get; set; }

    [Required]
    [Column("product_description")]
    public required string Description { get; set; }

    [Required]
    public double Price { get; set; }

    public int Stock { get; set; }

    [Column("image_url")]
    public required string? ImageUrl { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    // Foreign Key
    [Required]
    public long CategoryId { get; set; }

    // Navigation Property
    public Category? Category { get; set; }
}