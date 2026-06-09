namespace FreshBasket.Dto
{
    public class ProductResDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public double Price { get; set; }

        public int Stock { get; set; }

        public string? ImageUrl { get; set; }

        public string? CategoryName { get; set; }

        public long CategoryId { get; set; }
    }
}