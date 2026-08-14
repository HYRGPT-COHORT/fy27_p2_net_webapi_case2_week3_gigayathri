using Microsoft.AspNetCore.Mvc;

using OnlineShoppingApplication.DTO_s;

using OnlineShoppingApplication.Interfaces;

namespace OnlineShoppingApplication.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    public class UsersController : ControllerBase

    {

        private readonly IUserService _userService;

        public UsersController(IUserService userService)

        {

            _userService = userService;

        }

        [HttpPost("Register")]

        public async Task<ActionResult<UserResponse>> Register(UserRegisterRequest request)

        {

            if (!ModelState.IsValid)

                return BadRequest(ModelState);

            try

            {

                var response = await _userService.RegisterAsync(request);

                return StatusCode(StatusCodes.Status201Created,response);

            }

            catch (InvalidOperationException ex)

            {

                return Conflict(new {message = ex.Message});

            }

        }

        [HttpPost("Login")]

        public async Task<ActionResult<LoginResponse>> Login(UserLoginRequest request)

        {

            if (!ModelState.IsValid)

                return BadRequest(ModelState);

            var response = await _userService.LoginAsync(request);

            if (response is null)

            {

                return Unauthorized(new{message = "Invalid email or password." });

            }

            return Ok(response);

        }

    }

}
