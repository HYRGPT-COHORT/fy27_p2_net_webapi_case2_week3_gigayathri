using Microsoft.EntityFrameworkCore;

using OnlineShoppingApplication.Data;

using OnlineShoppingApplication.Interfaces;

using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Repositories

{

    public class CartRepository : ICartRepository

    {

        private readonly ShoppingDbContext _context;

        public CartRepository(ShoppingDbContext context)

        {

            _context = context;

        }

        public async Task<bool> UserExistsAsync(int userId)

        {

            return await _context.Users.AnyAsync(user => user.UserId == userId);

        }

        public async Task<ProductModel?> GetProductAsync(int productId)

        {

            return await _context.Products.FirstOrDefaultAsync(product => product.ProductId == productId);

        }

        public async Task<CartItemModel?> GetCartItemAsync(int userId,int productId)

        {

            return await _context.CartItems

                .Include(item => item.Product)

                .FirstOrDefaultAsync(item =>

                    item.UserId == userId &&

                    item.ProductId == productId);

        }

        public async Task<List<CartItemModel>> GetCartItemsAsync(int userId)

        {

            return await _context.CartItems

                .AsNoTracking()

                .Include(item => item.Product)

                .Where(item => item.UserId == userId)

                .ToListAsync();

        }

        public async Task AddAsync(CartItemModel cartItem)

        {

            await _context.CartItems.AddAsync(cartItem);

        }

        public void Remove(CartItemModel cartItem)

        {

            _context.CartItems.Remove(cartItem);

        }

        public async Task SaveChangesAsync()

        {

            await _context.SaveChangesAsync();

        }

    }

}
