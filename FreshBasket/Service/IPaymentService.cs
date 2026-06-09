using FreshBasket.Dto;

namespace FreshBasket.Service;

public interface IPaymentService
{
    Task<PaymentResponseDto>
        CreatePaymentAsync(
            PaymentRequestDto dto);

    Task<string>
        VerifyPaymentAsync(
            PaymentVerificationRequestDto dto);
}