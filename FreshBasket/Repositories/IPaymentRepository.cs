using FreshBasket.Models;

namespace FreshBasket.Repositories
{

    public interface IPaymentRepository
    {
        Task AddAsync(Payment payment);

        Task<Payment?> GetByRazorpayOrderIdAsync(
            string razorpayOrderId);

        Task SaveChangesAsync();
    }
}