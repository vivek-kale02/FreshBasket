using FreshBasket.Dto;
using FreshBasket.Models;

namespace FreshBasket.Service
{
    public interface IOrderService
    {
        Task<OrderResDto>
            PlaceOrderAsync(
                OrderReqDto dto);

        Task<IEnumerable<OrderResDto>>
            GetMyOrdersAsync();

        Task<IEnumerable<OrderResDto>>
            GetAllOrdersAsync();

        Task MarkOrderPaidAsync(
            long orderId,
            string paymentId);

        Task<OrderResDto>
            UpdateOrderStatusAsync(
                long orderId,
                OrderStatus status);
    }
}