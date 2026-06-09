namespace FreshBasket.Dto
{
    public class JwtDto
    {
        public long UserId { get; set; }

        public string? Email { get; set; }

        public string? Role { get; set; }
    }
}