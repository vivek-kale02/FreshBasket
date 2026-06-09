namespace FreshBasket.Models;

public abstract class BaseEntity
{
    public long Id { get; set; }

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}