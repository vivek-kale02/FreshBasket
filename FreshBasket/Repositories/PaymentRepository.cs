using FreshBasket.Data;
using FreshBasket.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshBasket.Repositories
{

    public class PaymentRepository
        : IPaymentRepository
    {
        private readonly AppDbContext _context;

        public PaymentRepository(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            Payment payment)
        {
            await _context.Payments
                .AddAsync(payment);
        }

        public async Task<Payment?>
            GetByRazorpayOrderIdAsync(
                string razorpayOrderId)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(
                    p =>
                        p.RazorpayOrderId
                        == razorpayOrderId);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}