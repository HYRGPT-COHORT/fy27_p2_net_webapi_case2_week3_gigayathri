using OnlineShoppingApplication.DTO_s;

using OnlineShoppingApplication.Interfaces;

using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Services

{

    public class OrderService : IOrderService

    {

        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)

        {

            _orderRepository = orderRepository;

        }

        public async Task<OrderResponse> CheckoutAsync(CheckoutRequest request)

        {

            var cartItems = await _orderRepository.GetCartItemsAsync(request.UserId);

            if (!cartItems.Any())

                throw new InvalidOperationException("Cart is empty.");

            var validPaymentMethods = new Dictionary<string, string>( StringComparer.OrdinalIgnoreCase)

                {

                    ["cashondelivery"] = "CashOnDelivery",

                    ["creditcard"] = "CreditCard",

                    ["upi"] = "UPI"

                };

            if (string.IsNullOrWhiteSpace(request.PaymentMethod) ||

                !validPaymentMethods.TryGetValue(request.PaymentMethod.Trim(),out var paymentMethod))

            {

                throw new ArgumentException("Accepted payment methods are CashOnDelivery,CreditCard,UPI");

            }

            foreach (var item in cartItems)

            {

                if (item.Product is null)

                {

                    throw new KeyNotFoundException( $"Product with ID {item.ProductId} not found.");

                }

                if (item.Quantity > item.Product.AvailableQuantity)

                {

                    throw new InvalidOperationException($"Insufficient stock for {item.Product.ProductName}.");

                }

            }

            var totalAmount = cartItems.Sum(item => item.Quantity * item.Product!.Price);

            await _orderRepository.BeginTransactionAsync();

            try

            {

                var order = new OrderModel

                {

                    UserId = request.UserId,

                    OrderDate = DateTime.Now,

                    TotalAmount = totalAmount,

                    PaymentMethod = paymentMethod

                };

                await _orderRepository.AddOrderAsync(order);

                await _orderRepository.SaveChangesAsync();

                foreach (var item in cartItems)

                {

                    var orderDetail = new OrderDetailsModel

                    {

                        OrderId = order.OrderId,

                        ProductId = item.ProductId,

                        Quantity = item.Quantity,

                        Price = item.Product!.Price

                    };

                    await _orderRepository.AddOrderDetailsAsync(orderDetail);

                    item.Product.AvailableQuantity -= item.Quantity;

                }

                _orderRepository.RemoveCartItems(cartItems);

                await _orderRepository.SaveChangesAsync();

                await _orderRepository.CommitTransactionAsync();

                return new OrderResponse

                {

                    OrderId = order.OrderId,

                    UserId = order.UserId,

                    OrderDate = order.OrderDate,

                    PaymentMethod = order.PaymentMethod,

                    TotalAmount = order.TotalAmount,

                    Items = cartItems.Select(item => new OrderItemResponse

                    {

                        ProductId = item.ProductId,

                        ProductName = item.Product!.ProductName,

                        Quantity = item.Quantity,

                        UnitPrice = item.Product.Price,

                        LineTotal = item.Quantity * item.Product.Price

                    }).ToList()

                };

            }

            catch

            {

                await _orderRepository.RollbackTransactionAsync();

                throw;

            }

        }

        public async Task<List<OrderResponse>> GetOrderHistoryAsync( int userId)

        {

            var orders = await _orderRepository.GetOrdersAsync(userId);

            return orders.Select(order => new OrderResponse

            {

                OrderId = order.OrderId,

                UserId = order.UserId,

                OrderDate = order.OrderDate,

                PaymentMethod = order.PaymentMethod,

                TotalAmount = order.TotalAmount,

                Items = order.OrderDetails.Select(detail =>new OrderItemResponse

                    {

                        ProductId = detail.ProductId,

                        ProductName = detail.Product?.ProductName?? string.Empty,

                        Quantity = detail.Quantity,

                        UnitPrice = detail.Price,

                        LineTotal = detail.Quantity * detail.Price

                    }).ToList()

            }).ToList();

        }

    }

}
