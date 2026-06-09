using FreshBasket.Data;
using FreshBasket.Dto;
using FreshBasket.Models;
using FreshBasket.Repositories;
using FreshBasket.Security;

namespace FreshBasket.Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly ICartRepository _cartRepo;
        private readonly IUserRepository _userRepo;
        private readonly CurrentUserService _currentUserService;
        private readonly AppDbContext _context;
        private readonly IAddressRepository
    _addressRepo;

        public OrderService(
    IOrderRepository orderRepo,
    ICartRepository cartRepo,
    IUserRepository userRepo,
    IAddressRepository addressRepo,
    CurrentUserService currentUserService,
    AppDbContext context)
        {
            _orderRepo = orderRepo;
            _cartRepo = cartRepo;
            _userRepo = userRepo;
            _addressRepo = addressRepo;
            _currentUserService =
                currentUserService;
            _context = context;
        }

        public async Task<OrderResDto>
            PlaceOrderAsync(
                OrderReqDto dto)
        {
            long userId =
                _currentUserService
                    .GetCurrentUserId();

            User? user =
                await _userRepo
                    .GetByIdAsync(userId);

            if (user == null)
            {
                throw new Exception(
                    "User not found");
            }

            Cart? cart =
                await _cartRepo
                    .GetByUserIdAsync(userId);

            if (cart == null)
            {
                throw new Exception(
                    "Cart not found");
            }

            if (!cart.CartItems.Any())
            {
                throw new Exception(
                    "Cart is empty");
            }

            Address? address =
    await _addressRepo
        .GetByIdAsync(
            dto.AddressId);

            if (address == null)
            {
                throw new Exception(
                    "Address not found");
            }

            if (address.UserId != userId)
            {
                throw new Exception(
                    "Address does not belong to current user");
            }

            Order order = new()
            {
                UserId = user.Id,
                User = user,

                OrderDate =
                    DateTime.UtcNow,

                Status =
                    OrderStatus.Pending,

                ShippingAddress =
                    new OrderAddress
                    {
                        AddressLine =
                            address.AddressLine,

                        City =
                            address.City,

                        State =
                            address.State,

                        Pincode =
                            address.Pincode,

                        Country =
                            address.Country
                    },
               
            };

            double total = 0;

            foreach (
                CartItem cartItem
                in cart.CartItems)
            {
                OrderItem orderItem =
                    new()
                    {
                        ProductId =
                            cartItem.ProductId,

                        Product =
                            cartItem.Product,

                        Quantity =
                            cartItem.Quantity,

                        PriceAtPurchase =
                            cartItem.Product.Price
                    };

                order.OrderItems
                    .Add(orderItem);

                total +=
                    cartItem.Product.Price *
                    cartItem.Quantity;
            }

            order.TotalAmount =
                total;

            await _orderRepo
                .AddOrderAsync(order);

            cart.CartItems.Clear();

            cart.TotalAmount = 0;

            await _orderRepo
                .SaveChangesAsync();

            return MapOrder(order);
        }

        public async Task<
            IEnumerable<OrderResDto>>
            GetMyOrdersAsync()
        {
            long userId =
                _currentUserService
                    .GetCurrentUserId();

            var orders =
                await _orderRepo
                    .GetByUserIdAsync(userId);

            return orders
                .Select(MapOrder);
        }

        public async Task<
            IEnumerable<OrderResDto>>
            GetAllOrdersAsync()
        {
            var orders =
                await _orderRepo
                    .GetAllAsync();

            return orders
                .Select(MapOrder);
        }

        public async Task
            MarkOrderPaidAsync(
                long orderId,
                string paymentId)
        {
            Order? order =
                await _orderRepo
                    .GetByIdAsync(orderId);

            if (order == null)
            {
                throw new Exception(
                    "Order not found");
            }

            order.IsPaid = true;

            order.PaymentTransactionId =
                paymentId;

            order.Status =
                OrderStatus.Confirmed;

            await _orderRepo
                .SaveChangesAsync();
        }

        public async Task<OrderResDto>
            UpdateOrderStatusAsync(
                long orderId,
                OrderStatus status)
        {
            Order? order =
                await _orderRepo
                    .GetByIdAsync(orderId);

            if (order == null)
            {
                throw new Exception(
                    "Order not found");
            }

            order.Status = status;

            await _orderRepo
                .SaveChangesAsync();

            return MapOrder(order);
        }

        private static OrderResDto
            MapOrder(Order order)
        {
            return new OrderResDto
            {
                OrderId =
                    order.Id,

                OrderDate =
                    order.OrderDate,

                Status =
                    order.Status.ToString(),

                TotalAmount =
                    order.TotalAmount,

                Items =
                    order.OrderItems
                        .Select(item =>
                            new OrderItemResDto
                            {
                                ProductId =
                                    item.ProductId,

                                ProductName =
                                    item.Product?.Name,

                                Quantity =
                                    item.Quantity,

                                PriceAtPurchase =
                                    item.PriceAtPurchase,

                                SubTotal =
                                    item.PriceAtPurchase *
                                    item.Quantity
                            })
                        .ToList()
            };
        }
    }
}