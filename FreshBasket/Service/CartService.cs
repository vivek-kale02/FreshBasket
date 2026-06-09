using FreshBasket.Dto;
using FreshBasket.Models;
using FreshBasket.Repositories;
using FreshBasket.Security;

namespace FreshBasket.Service
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;
        private readonly IUserRepository _userRepo;
        private readonly CurrentUserService _currentUserService;

        public CartService(
            ICartRepository cartRepo,
            IProductRepository productRepo,
            IUserRepository userRepo,
            CurrentUserService currentUserService)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
            _userRepo = userRepo;
            _currentUserService =
                currentUserService;
        }

        public async Task<CartResponseDto>
            AddToCartAsync(
                CartRequestDto dto)
        {
            long userId =
                _currentUserService
                    .GetCurrentUserId();

            Cart? cart =
                await _cartRepo
                    .GetByUserIdAsync(userId);

            if (cart == null)
            {
                User? user =
                    await _userRepo
                        .GetByIdAsync(userId);

                if (user == null)
                {
                    throw new Exception(
                        "User not found");
                }

                cart = new Cart
                {
                    UserId = userId,
                    User = user,
                    TotalAmount = 0
                };

                await _cartRepo
                    .AddCartAsync(cart);

                await _cartRepo
                    .SaveChangesAsync();
            }

            Product? product =
                await _productRepo
                    .GetByIdAsync(dto.ProductId);

            if (product == null)
            {
                throw new Exception(
                    "Product not found");
            }

            CartItem? cartItem =
                cart.CartItems
                    .FirstOrDefault(
                        ci =>
                            ci.ProductId ==
                            dto.ProductId);

            if (cartItem == null)
            {
                cartItem = new CartItem
                {
                    ProductId =
                        product.Id,

                    Product =
                        product,

                    CartId =
                        cart.Id,

                    Cart =
                        cart,

                    Quantity =
                        dto.Quantity,

                    TotalPrice =
                        dto.Quantity *
                        product.Price
                };

                cart.CartItems
                    .Add(cartItem);
            }
            else
            {
                cartItem.Quantity +=
                    dto.Quantity;

                cartItem.TotalPrice =
                    cartItem.Quantity *
                    product.Price;
            }

            RecalculateTotal(cart);

            await _cartRepo
                .SaveChangesAsync();

            return MapToResponse(cart);
        }

        public async Task<CartResponseDto>
            GetMyCartAsync()
        {
            long userId =
                _currentUserService
                    .GetCurrentUserId();

            Cart? cart =
                await _cartRepo
                    .GetByUserIdAsync(userId);

            if (cart == null)
            {
                throw new Exception(
                    "Cart not found");
            }

            return MapToResponse(cart);
        }

        public async Task<CartResponseDto>
            UpdateCartItemAsync(
                CartRequestDto dto)
        {
            long userId =
                _currentUserService
                    .GetCurrentUserId();

            Cart? cart =
                await _cartRepo
                    .GetByUserIdAsync(userId);

            if (cart == null)
            {
                throw new Exception(
                    "Cart not found");
            }

            CartItem? item =
                cart.CartItems
                    .FirstOrDefault(
                        ci =>
                            ci.ProductId ==
                            dto.ProductId);

            if (item == null)
            {
                throw new Exception(
                    "Item not found");
            }

            item.Quantity =
                dto.Quantity;

            item.TotalPrice =
                dto.Quantity *
                item.Product.Price;

            RecalculateTotal(cart);

            await _cartRepo
                .SaveChangesAsync();

            return MapToResponse(cart);
        }

        public async Task<CartResponseDto>
            RemoveCartItemAsync(
                long productId)
        {
            long userId =
                _currentUserService
                    .GetCurrentUserId();

            Cart? cart =
                await _cartRepo
                    .GetByUserIdAsync(userId);

            if (cart == null)
            {
                throw new Exception(
                    "Cart not found");
            }

            CartItem? item =
                cart.CartItems
                    .FirstOrDefault(
                        ci =>
                            ci.ProductId ==
                            productId);

            if (item == null)
            {
                throw new Exception(
                    "Item not found");
            }

            cart.CartItems
                .Remove(item);

            RecalculateTotal(cart);

            await _cartRepo
                .SaveChangesAsync();

            return MapToResponse(cart);
        }

        public async Task ClearCartAsync()
        {
            long userId =
                _currentUserService
                    .GetCurrentUserId();

            Cart? cart =
                await _cartRepo
                    .GetByUserIdAsync(userId);

            if (cart == null)
            {
                throw new Exception(
                    "Cart not found");
            }

            cart.CartItems.Clear();

            cart.TotalAmount = 0;

            await _cartRepo
                .SaveChangesAsync();
        }

        private static void
            RecalculateTotal(
                Cart cart)
        {
            cart.TotalAmount =
                cart.CartItems
                    .Sum(ci =>
                        ci.TotalPrice);
        }

        private static CartResponseDto
            MapToResponse(
                Cart cart)
        {
            return new CartResponseDto
            {
                Id = cart.Id,

                TotalAmount =
                    cart.TotalAmount,

                CartItems =
                    cart.CartItems
                        .Select(ci =>
                            new CartItemResponseDto
                            {
                                CartItemId =
                                    ci.Id,

                                ProductId =
                                    ci.ProductId,

                                Quantity =
                                    ci.Quantity,

                                TotalPrice =
                                    ci.TotalPrice
                            })
                        .ToList()
            };
        }
    }
}