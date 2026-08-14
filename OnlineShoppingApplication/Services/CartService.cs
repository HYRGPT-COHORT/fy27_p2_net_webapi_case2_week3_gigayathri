using OnlineShoppingApplication.DTO_s;

using OnlineShoppingApplication.Interfaces;

using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Services

{

    public class CartService : ICartService

    {

        private readonly ICartRepository _cartRepository;

        public CartService(ICartRepository cartRepository)

        {

            _cartRepository = cartRepository;

        }

        public async Task<CartResponse> GetCartAsync(int userId)

        {

            if (!await _cartRepository.UserExistsAsync(userId))

                throw new KeyNotFoundException($"User with ID {userId} was not found.");

            var items = (await _cartRepository.GetCartItemsAsync(userId)).Select(CreateCartItemResponse).ToList();

            return new CartResponse

            {

                UserId = userId,

                ItemCount = items.Sum(item => item.Quantity),

                TotalAmount = items.Sum(item => item.LineTotal),

                Items = items

            };

        }

        public async Task<CartItemResponse> AddToCartAsync(AddCartItemRequest request)

        {

            if (!await _cartRepository.UserExistsAsync(request.UserId))

                throw new KeyNotFoundException(

                    $"User with ID {request.UserId} was not found.");

            var product = await _cartRepository.GetProductAsync(request.ProductId);

            if (product is null)

                throw new KeyNotFoundException($"Product with ID {request.ProductId} was not found.");

            var cartItem = await _cartRepository.GetCartItemAsync(request.UserId,request.ProductId);

            var finalQuantity =(cartItem?.Quantity ?? 0) + request.Quantity;

            if (finalQuantity > product.AvailableQuantity)

                throw new InvalidOperationException( $"Only {product.AvailableQuantity} units of this product are available.");

            if (cartItem is null)

            {

                cartItem = new CartItemModel

                {

                    UserId = request.UserId,

                    ProductId = request.ProductId,

                    Quantity = request.Quantity

                };

                await _cartRepository.AddAsync(cartItem);

            }

            else

            {

                cartItem.Quantity = finalQuantity;

            }

            await _cartRepository.SaveChangesAsync();

            return CreateCartItemResponse(product, finalQuantity);

        }

        public async Task<CartItemResponse?> UpdateCartItemAsync(int userId,int productId,UpdateCartItemRequest request)

        {

            var cartItem = await _cartRepository.GetCartItemAsync(userId, productId);

            if (cartItem is null)

                return null;

            if (request.Quantity > cartItem.Product!.AvailableQuantity)

                throw new InvalidOperationException($"Only {cartItem.Product.AvailableQuantity} units of this product are available.");

            cartItem.Quantity = request.Quantity;

            await _cartRepository.SaveChangesAsync();

            return CreateCartItemResponse(cartItem.Product,request.Quantity);

        }

        public async Task<bool> RemoveFromCartAsync(int userId, int productId)

        {

            var cartItem = await _cartRepository.GetCartItemAsync(userId, productId);

            if (cartItem is null)

                return false;

            _cartRepository.Remove(cartItem);

            await _cartRepository.SaveChangesAsync();

            return true;

        }

        private static CartItemResponse CreateCartItemResponse(

            CartItemModel item)

        {

            return CreateCartItemResponse(item.Product!,item.Quantity);

        }

        private static CartItemResponse CreateCartItemResponse(

            ProductModel product,int quantity)

        {

            return new CartItemResponse

            {

                ProductId = product.ProductId,

                ProductName = product.ProductName,

                Quantity = quantity,

                UnitPrice = product.Price,

                LineTotal = quantity * product.Price

            };

        }

    }

}
