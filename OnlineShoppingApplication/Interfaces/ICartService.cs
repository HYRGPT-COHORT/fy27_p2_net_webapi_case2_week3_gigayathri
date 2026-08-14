using OnlineShoppingApplication.DTO_s;

namespace OnlineShoppingApplication.Interfaces

{

    public interface ICartService

    {

        Task<CartResponse> GetCartAsync(int userId);

        Task<CartItemResponse> AddToCartAsync(AddCartItemRequest request);

        Task<CartItemResponse?> UpdateCartItemAsync(int userId,int productId,UpdateCartItemRequest request);

        Task<bool> RemoveFromCartAsync(int userId, int productId);

    }

}
