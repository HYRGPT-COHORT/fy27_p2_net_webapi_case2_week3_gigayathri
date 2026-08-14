using OnlineShoppingApplication.DTO_s;

namespace OnlineShoppingApplication.Interfaces
{
    public interface IUserService
    {
        Task<UserResponse> RegisterAsync(UserRegisterRequest request);
        Task<LoginResponse?> LoginAsync(UserLoginRequest request);
    }
}
