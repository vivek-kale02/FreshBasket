using FreshBasket.Dto;
using FreshBasket.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshBasket.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentController
    : ControllerBase
{
    private readonly IPaymentService
        _paymentService;

    public PaymentController(
        IPaymentService paymentService)
    {
        _paymentService =
            paymentService;
    }

    [HttpPost("create")]
    public async Task<ActionResult>
        CreatePayment(
            PaymentRequestDto dto)
    {
        return Ok(
            await _paymentService
                .CreatePaymentAsync(dto));
    }

    [HttpPost("verify")]
    public async Task<ActionResult>
        VerifyPayment(
            PaymentVerificationRequestDto dto)
    {
        return Ok(
            await _paymentService
                .VerifyPaymentAsync(dto));
    }
}