using OnlineShoppingApplication.DTO_s;

namespace OnlineShoppingApplication.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponse> CheckoutAsync(CheckoutRequest request);
        Task<List<OrderResponse>> GetOrderHistoryAsync(int userId);
    }
}
