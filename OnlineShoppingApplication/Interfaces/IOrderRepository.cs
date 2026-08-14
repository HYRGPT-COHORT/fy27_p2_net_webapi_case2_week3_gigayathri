using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Interfaces
{
    public interface IOrderRepository
    {
        Task<List<CartItemModel>> GetCartItemsAsync(int userId);
        Task<List<OrderModel>> GetOrdersAsync(int userId);
        Task AddOrderAsync(OrderModel order);
        Task AddOrderDetailsAsync(OrderDetailsModel orderDetail);
        void RemoveCartItems(List<CartItemModel> cartItems);
        Task SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
