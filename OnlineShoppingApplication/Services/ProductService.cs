using OnlineShoppingApplication.DTO_s;

using OnlineShoppingApplication.Interfaces;

namespace OnlineShoppingApplication.Services

{

    public class ProductService : IProductService

    {

        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)

        {

            _productRepository = productRepository;

        }

        public async Task<List<ProductResponse>> GetProductsAsync(CancellationToken cancellationToken)

        {

            var products = await _productRepository.GetProductsAsync(cancellationToken);

            return products.Select(product => new ProductResponse

            {

                ProductId = product.ProductId,

                ProductName = product.ProductName,

                Description = product.Description,

                CategoryId = product.CategoryId,

                CategoryName = product.Category?.CategoryName,

                Price = product.Price,

                AvailableQuantity = product.AvailableQuantity,

                ProductUrl = product.ProductUrl

            }).ToList();

        }

        public async Task<ProductResponse?> GetProductByIdAsync(int id, CancellationToken cancellationToken)

        {

            var product = await _productRepository.GetProductByIdAsync(id, cancellationToken);

            if (product is null)

                return null;

            return new ProductResponse

            {

                ProductId = product.ProductId,

                ProductName = product.ProductName,

                Description = product.Description,

                CategoryId = product.CategoryId,

                CategoryName = product.Category?.CategoryName,

                Price = product.Price,

                AvailableQuantity = product.AvailableQuantity,

                ProductUrl = product.ProductUrl

            };

        }

    }

}
