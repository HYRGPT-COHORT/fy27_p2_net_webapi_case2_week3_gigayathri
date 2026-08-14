using OnlineShoppingApplication.DTO_s;
using OnlineShoppingApplication.Interfaces;
using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Services
{
    public class UserService:IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<UserResponse> RegisterAsync(UserRegisterRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var user = new UserModel
            {
                Name = request.Name.Trim(),
                Email = email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Mobile = request.Mobile.Trim()
            };
            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();
            return new UserResponse
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                Mobile = user.Mobile
            };
        }
        public async Task<LoginResponse?> LoginAsync(UserLoginRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var user = await _userRepository.GetByEmailAsync(email);
            if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            {
                return null;
            }
            return new LoginResponse
            {
                Message = "Login successful.",
                User = new UserResponse
                {
                    UserId = user.UserId,
                    Name = user.Name,
                    Email = user.Email,
                    Mobile = user.Mobile
                }
            };
        }
    }
}
