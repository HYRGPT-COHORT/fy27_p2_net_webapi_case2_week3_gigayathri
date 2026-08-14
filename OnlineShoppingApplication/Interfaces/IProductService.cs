using OnlineShoppingApplication.DTO_s;

namespace OnlineShoppingApplication.Services

{
    public interface IProductService
    {
        Task<List<ProductResponse>> GetProductsAsync(CancellationToken cancellationToken);
        Task<ProductResponse?> GetProductByIdAsync(int id,CancellationToken cancellationToken);
    }
}
