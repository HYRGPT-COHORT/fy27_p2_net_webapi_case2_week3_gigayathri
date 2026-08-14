using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> EmailExistsAsync(string email);
        Task<UserModel?> GetByEmailAsync(string email);
        Task AddAsync(UserModel user);
        Task SaveChangesAsync();
    }
}
