using OnlineShoppingApplication.Data;
using Microsoft.EntityFrameworkCore;
using OnlineShoppingApplication.Interfaces;
using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Repository
{
    public class ProductRepository:IProductRepository
    {
    private readonly ShoppingDbContext _context;
        public ProductRepository(ShoppingDbContext context)
        {
            _context = context;
        }
        public async Task<List<ProductModel>> GetProductsAsync(CancellationToken cancellationToken)
        {
            return await _context.Products.AsNoTracking().Include(product => product.Category).ToListAsync(cancellationToken);
        }
        public async Task<ProductModel?> GetProductByIdAsync(int id,CancellationToken cancellationToken)
        {
            return await _context.Products .AsNoTracking().Include(product => product.Category) .FirstOrDefaultAsync(product => product.ProductId == id,cancellationToken);
        }
    }
}