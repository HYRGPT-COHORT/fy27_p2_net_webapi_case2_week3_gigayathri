using Microsoft.AspNetCore.Mvc;

using OnlineShoppingApplication.DTO_s;

using OnlineShoppingApplication.Interfaces;

namespace OnlineShoppingApplication.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    public class CartsController : ControllerBase

    {

        private readonly ICartService _cartService;

        public CartsController(ICartService cartService)

        {

            _cartService = cartService;

        }

        // GET: api/Carts/1

        [HttpGet("{userId:int}")]

        public async Task<ActionResult<CartResponse>> GetCart(int userId)

        {

            if (userId <= 0)

                return BadRequest("UserId must be greater than zero.");

            try

            {

                var response = await _cartService.GetCartAsync(userId);

                return Ok(response);

            }

            catch (KeyNotFoundException ex)

            {

                return NotFound(ex.Message);

            }

        }

        // POST: api/Carts

        [HttpPost]

        public async Task<ActionResult<CartItemResponse>> AddToCart(AddCartItemRequest request)

        {

            if (request.UserId <= 0 || request.ProductId <= 0 ||request.Quantity <= 0)

            {

                return BadRequest("UserId, ProductId and Quantity must be greater than zero.");

            }

            try

            {

                var response = await _cartService.AddToCartAsync(request);

                return Ok(response);

            }

            catch (KeyNotFoundException ex)

            {

                return NotFound(ex.Message);

            }

            catch (InvalidOperationException ex)

            {

                return BadRequest(ex.Message);

            }

        }

        // PUT: api/Carts/1/10

        [HttpPut("{userId:int}/{productId:int}")]

        public async Task<ActionResult<CartItemResponse>> UpdateCartItem(int userId,int productId, UpdateCartItemRequest request)

        {

            if (userId <= 0 || productId <= 0 ||request.Quantity <= 0)

            {

                return BadRequest("UserId, ProductId and Quantity must be greater than zero.");

            }

            try

            {

                var response = await _cartService.UpdateCartItemAsync(userId,productId,request);

                if (response is null)

                {

                    return NotFound("This product was not found in the user's cart.");

                }

                return Ok(response);

            }

            catch (InvalidOperationException ex)

            {

                return BadRequest(ex.Message);

            }

        }

        // DELETE: api/Carts/1/10

        [HttpDelete("{userId:int}/{productId:int}")]

        public async Task<IActionResult> RemoveFromCart( int userId, int productId)

        {

            if (userId <= 0 || productId <= 0)

            {

                return BadRequest("UserId and ProductId must be greater than zero.");

            }

            var removed = await _cartService.RemoveFromCartAsync( userId,productId);

            if (!removed)

            {

                return NotFound( "This product was not found in the user's cart.");

            }

            return Ok("Product removed from cart.");

        }

    }

}
