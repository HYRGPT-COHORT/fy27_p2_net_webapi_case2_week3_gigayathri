using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Interfaces
{
    public interface ICartRepository
    {
        Task<bool> UserExistsAsync(int userId);
        Task<ProductModel?> GetProductAsync(int productId);
        Task<CartItemModel?> GetCartItemAsync( int userId, int productId);
        Task<List<CartItemModel>> GetCartItemsAsync(int userId);
        Task AddAsync(CartItemModel cartItem);
        void Remove(CartItemModel cartItem);
        Task SaveChangesAsync();
    }
}
