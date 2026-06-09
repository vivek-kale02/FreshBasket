using FreshBasket.Dto;
using FreshBasket.Repositories;
using Razorpay.Api;

using PaymentEntity = FreshBasket.Models.Payment;
using OrderEntity = FreshBasket.Models.Order;
using FreshBasket.Models;

namespace FreshBasket.Service;

public class PaymentService : IPaymentService
{
    private readonly IConfiguration _configuration;

    private readonly IPaymentRepository
        _paymentRepository;

    private readonly IOrderRepository
        _orderRepository;

    public PaymentService(
        IConfiguration configuration,
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository)
    {
        _configuration = configuration;
        _paymentRepository =
            paymentRepository;

        _orderRepository =
            orderRepository;
    }

    public async Task<PaymentResponseDto>
        CreatePaymentAsync(
            PaymentRequestDto dto)
    {
        string keyId =
            _configuration["Razorpay:KeyId"]!;

        string keySecret =
            _configuration["Razorpay:KeySecret"]!;

        RazorpayClient client =
            new RazorpayClient(
                keyId,
                keySecret);

        Dictionary<string, object>
            options = new();

        options.Add(
            "amount",
            (long)(dto.Amount * 100));

        options.Add(
            "currency",
            "INR");

        options.Add(
            "receipt",
            $"order_{dto.OrderId}");

        Razorpay.Api.Order
            razorpayOrder =
                client.Order.Create(
                    options);

        PaymentEntity payment =
    new PaymentEntity
    {
                OrderId =
                    dto.OrderId,

                Amount =
                    (long)(dto.Amount * 100),

                Currency =
                    "INR",

                RazorpayOrderId =
                    razorpayOrder["id"]
                        .ToString(),

                Status =
                    PaymentStatus.Created,

                Method =
                    PaymentMethod.UPI
            };

        await _paymentRepository
            .AddAsync(payment);

        await _paymentRepository
            .SaveChangesAsync();

        return new PaymentResponseDto
        {
            RazorpayOrderId =
                payment.RazorpayOrderId,

            Amount =
                payment.Amount,

            Currency =
                payment.Currency
        };
    }

    public async Task<string>
        VerifyPaymentAsync(
            PaymentVerificationRequestDto dto)
    {
        PaymentEntity? payment  =
            await _paymentRepository
                .GetByRazorpayOrderIdAsync(
                    dto.RazorpayOrderId);

        if (payment == null)
        {
            throw new Exception(
                "Payment not found");
        }

        payment.RazorpayPaymentId =
            dto.RazorpayPaymentId;

        payment.RazorpaySignature =
            dto.RazorpaySignature;

        payment.Status =
            PaymentStatus.Success;

        payment.PaymentDate =
            DateTime.UtcNow;

        try
        {
            await _paymentRepository
                .SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new Exception(
                ex.InnerException?.Message
                ?? ex.Message);
        }

        // Mark order as paid

        OrderEntity? order =
            await _orderRepository
                .GetByIdAsync(
                    payment.OrderId);

        if (order != null)
        {
            order.Status =
                OrderStatus.Confirmed;

            await _orderRepository
                .SaveChangesAsync();
        }

        return
            "Payment Verified Successfully";
    }
}