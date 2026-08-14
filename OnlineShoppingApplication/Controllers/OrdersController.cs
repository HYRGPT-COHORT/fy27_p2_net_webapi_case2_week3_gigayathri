using Microsoft.AspNetCore.Mvc;

using OnlineShoppingApplication.DTO_s;

using OnlineShoppingApplication.Interfaces;

namespace OnlineShoppingApplication.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    public class OrdersController : ControllerBase

    {

        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)

        {

            _orderService = orderService;

        }

        [HttpPost("checkout")]

        public async Task<ActionResult<OrderResponse>> Checkout(CheckoutRequest request)

        {

            if (!ModelState.IsValid)

                return BadRequest(ModelState);

            try

            {

                var response = await _orderService.CheckoutAsync(request);

                return Ok(response);

            }

            catch (ArgumentException ex)

            {

                return BadRequest(new{ message = ex.Message });

            }

            catch (KeyNotFoundException ex)

            {

                return NotFound(new { message = ex.Message });

            }

            catch (InvalidOperationException ex)

            {

                return BadRequest(new { message = ex.Message});

            }

        }

        [HttpGet("history/{userId:int}")]

        public async Task<ActionResult<List<OrderResponse>>> History( int userId)

        {

            if (userId <= 0)

                return BadRequest("UserId must be greater than zero.");

            var orders = await _orderService.GetOrderHistoryAsync(userId);

            return Ok(orders);

        }

    }

}
