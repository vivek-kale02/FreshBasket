using FreshBasket.Dto;
using FreshBasket.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshBasket.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AddressController
        : ControllerBase
    {
        private readonly IAddressService
            _addressService;

        public AddressController(
            IAddressService addressService)
        {
            _addressService =
                addressService;
        }

        [HttpPost]
        public async Task<ActionResult>
            CreateAddress(
                AddressReqDto dto)
        {
            return StatusCode(
                201,
                await _addressService
                    .CreateAddressAsync(dto));
        }

        [HttpGet]
        public async Task<ActionResult>
            GetAll()
        {
            return Ok(
                await _addressService
                    .GetAllAddressesAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult>
            GetById(
                long id)
        {
            return Ok(
                await _addressService
                    .GetAddressByIdAsync(id));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult>
            Delete(
                long id)
        {
            await _addressService
                .DeleteAddressAsync(id);

            return Ok(
                "Address deleted successfully");
        }
    }
}