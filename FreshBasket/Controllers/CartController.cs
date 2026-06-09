using FreshBasket.Dto;
using FreshBasket.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshBasket.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController
        : ControllerBase
    {
        private readonly ICartService
            _cartService;

        public CartController(
            ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpPost]
        public async Task<ActionResult>
            AddToCart(
                CartRequestDto dto)
        {
            return Ok(
                await _cartService
                    .AddToCartAsync(dto));
        }

        [HttpGet]
        public async Task<ActionResult>
            GetMyCart()
        {
            return Ok(
                await _cartService
                    .GetMyCartAsync());
        }

        [HttpPut]
        public async Task<ActionResult>
            UpdateCart(
                CartRequestDto dto)
        {
            return Ok(
                await _cartService
                    .UpdateCartItemAsync(dto));
        }

        [HttpDelete("{productId}")]
        public async Task<ActionResult>
            RemoveItem(
                long productId)
        {
            return Ok(
                await _cartService
                    .RemoveCartItemAsync(
                        productId));
        }

        [HttpDelete("clear")]
        public async Task<ActionResult>
            ClearCart()
        {
            await _cartService
                .ClearCartAsync();

            return NoContent();
        }
    }
}