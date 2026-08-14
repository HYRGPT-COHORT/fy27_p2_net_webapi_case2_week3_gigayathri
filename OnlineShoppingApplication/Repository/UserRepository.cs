using OnlineShoppingApplication.Data;
using OnlineShoppingApplication.Models;
using Microsoft.EntityFrameworkCore;
using OnlineShoppingApplication.Interfaces;
namespace OnlineShoppingApplication.Repository
{
    public class UserRepository: IUserRepository
    {
        private readonly ShoppingDbContext _context;
        public UserRepository(ShoppingDbContext context)
        {
            _context = context;
        }
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(user => user.Email == email);
        }
        public async Task<UserModel?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(user => user.Email == email);
        }
        public async Task AddAsync(UserModel user)
        {
            await _context.Users.AddAsync(user);
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
