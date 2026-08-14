using Microsoft.EntityFrameworkCore;

using OnlineShoppingApplication.Data;

using OnlineShoppingApplication.Interfaces;

using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Repositories

{

    public class OrderRepository : IOrderRepository

    {

        private readonly ShoppingDbContext _context;

        public OrderRepository(ShoppingDbContext context)

        {

            _context = context;

        }

        public async Task<List<CartItemModel>> GetCartItemsAsync(int userId)

        {

            return await _context.CartItems.Include(item => item.Product).Where(item => item.UserId == userId).ToListAsync();

        }

        public async Task<List<OrderModel>> GetOrdersAsync(int userId)

        {

            return await _context.Orders

                .AsNoTracking()

                .Include(order => order.OrderDetails)

                .ThenInclude(detail => detail.Product)

                .Where(order => order.UserId == userId)

                .OrderByDescending(order => order.OrderDate)

                .ToListAsync();

        }

        public async Task AddOrderAsync(OrderModel order)

        {

            await _context.Orders.AddAsync(order);

        }

        public async Task AddOrderDetailsAsync(OrderDetailsModel orderDetail)

        {

            await _context.OrderDetails.AddAsync(orderDetail);

        }

        public void RemoveCartItems(List<CartItemModel> cartItems)

        {

            _context.CartItems.RemoveRange(cartItems);

        }

        public async Task SaveChangesAsync()

        {

            await _context.SaveChangesAsync();

        }

        public async Task BeginTransactionAsync()

        {

            await _context.Database.BeginTransactionAsync();

        }

        public async Task CommitTransactionAsync()

        {

            await _context.Database.CurrentTransaction!.CommitAsync();

        }

        public async Task RollbackTransactionAsync()

        {

            if (_context.Database.CurrentTransaction != null)

                await _context.Database.CurrentTransaction.RollbackAsync();

        }

    }

}
