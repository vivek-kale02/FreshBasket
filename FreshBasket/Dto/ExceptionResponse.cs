namespace FreshBasket.Dto
{
    public class ExceptionResponse
    {
        public string Message { get; set; }

        public string Status { get; set; }

        public DateTime Date { get; set; }

        public ExceptionResponse(string message, string status)
        {
            Message = message;
            Status = status;
            Date = DateTime.UtcNow;
        }
    }
}