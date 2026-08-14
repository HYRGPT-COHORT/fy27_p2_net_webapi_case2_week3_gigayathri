using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Interfaces
{
    public interface IProductRepository
    {
        Task<List<ProductModel>> GetProductsAsync(CancellationToken cancellationToken);
        Task<ProductModel?> GetProductByIdAsync( int id,  CancellationToken cancellationToken);
    }
}
