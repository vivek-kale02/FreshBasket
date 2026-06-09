using FreshBasket.Dto;
using FreshBasket.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshBasket.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // SIGNUP (PUBLIC)
        [AllowAnonymous]
        [HttpPost("signup")]
        public async Task<ActionResult<UserResDto>> Register(
            [FromBody] UserReqDto dto)
        {
            UserResDto user =
                await _userService.RegisterAsync(dto);

            return StatusCode(201, user);
        }

        // SIGNIN (PUBLIC)
        [AllowAnonymous]
        [HttpPost("signin")]
        public async Task<ActionResult<LoginResDto>> Login(
            [FromBody] LoginReqDto dto)
        {
            LoginResDto? response =
                await _userService.LoginAsync(dto);

            if (response == null)
            {
                return Unauthorized(
                    "Invalid email or password");
            }

            return Ok(response);
        }

        // GET USER BY ID (ADMIN)
        [Authorize(Policy = "AdminOnly")]
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResDto>> GetById(
            [FromRoute] long id)
        {
            UserResDto? user =
                await _userService.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound("User not found");
            }

            return Ok(user);
        }

        // GET ALL USERS (ADMIN ONLY)
        [Authorize(Policy = "AdminOnly")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserResDto>>> GetAll()
        {
            var users =
                await _userService.GetAllAsync();

            return Ok(users);
        }

        // DELETE USER (ADMIN ONLY)
        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(
            [FromRoute] long id)
        {
            string message =
                await _userService.DeleteAsync(id);

            return Ok(message);
        }
    }
}