namespace FreshBasket.Dto
{
    public class AddressResDto
    {
        public long Id { get; set; }

        public string? AddressLine { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? Pincode { get; set; }

        public string? Country { get; set; }

        public bool IsDefault { get; set; }
    }
}