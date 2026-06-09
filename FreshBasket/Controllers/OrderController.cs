using FreshBasket.Dto;
using FreshBasket.Models;
using FreshBasket.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshBasket.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController
        : ControllerBase
    {
        private readonly IOrderService
            _orderService;

        public OrderController(
            IOrderService orderService)
        {
            _orderService =
                orderService;
        }

        [HttpPost]
        public async Task<ActionResult>
            PlaceOrder(
                OrderReqDto dto)
        {
            return StatusCode(
                201,
                await _orderService
                    .PlaceOrderAsync(dto));
        }

        [HttpGet("my-orders")]
        public async Task<ActionResult>
            GetMyOrders()
        {
            return Ok(
                await _orderService
                    .GetMyOrdersAsync());
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpGet]
        public async Task<ActionResult>
            GetAllOrders()
        {
            return Ok(
                await _orderService
                    .GetAllOrdersAsync());
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPut("{orderId}/paid")]
        public async Task<ActionResult>
            MarkPaid(
                long orderId,
                string paymentId)
        {
            await _orderService
                .MarkOrderPaidAsync(
                    orderId,
                    paymentId);

            return Ok(
                "Order marked paid");
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPut("{orderId}/status")]
        public async Task<ActionResult>
            UpdateStatus(
                long orderId,
                OrderStatus status)
        {
            return Ok(
                await _orderService
                    .UpdateOrderStatusAsync(
                        orderId,
                        status));
        }
    }
}