using Microsoft.AspNetCore.Mvc;
using OnlineShoppingApplication.DTO_s;
using OnlineShoppingApplication.Services;

namespace OnlineShoppingApplication.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    public class ProductsController : ControllerBase

    {

        private readonly IProductService _productService;

        public ProductsController(IProductService productService)

        {

            _productService = productService;

        }

        // GET: api/Products

        [HttpGet]

        public async Task<ActionResult<IEnumerable<ProductResponse>>> GetProducts(CancellationToken cancellationToken)

        {

            var products = await _productService.GetProductsAsync(cancellationToken);

            return Ok(products);

        }

        // GET: api/Products/5

        [HttpGet("{id:int}")]

        public async Task<ActionResult<ProductResponse>> GetProductById(int id,CancellationToken cancellationToken)

        {

            if (id <= 0)

            {
                  return BadRequest(new{message = "Product ID must be greater than zero." });

            }

            var product = await _productService.GetProductByIdAsync(id, cancellationToken);

            if (product is null)

            {

                return NotFound(new { message = $"Product with ID {id} was not found." });

            }

            return Ok(product);

        }

    }

}
