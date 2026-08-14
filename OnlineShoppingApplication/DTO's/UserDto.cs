using System.ComponentModel.DataAnnotations;

namespace OnlineShoppingApplication.DTO_s

{

    public class UserRegisterRequest

    {

        [Required]

        [StringLength(100)]

        public string Name { get; set; } = string.Empty;

        [Required]

        [EmailAddress]

        public string Email { get; set; } = string.Empty;

        [Required]

        [MinLength(6)]

        public string Password { get; set; } = string.Empty;

        [Required]

        [Phone]

        public string Mobile { get; set; } = string.Empty;

    }

    public class UserLoginRequest

    {

        [Required]

        [EmailAddress]

        public string Email { get; set; } = string.Empty;

        [Required]

        public string Password { get; set; } = string.Empty;

    }

    public class UserResponse

    {

        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Mobile { get; set; } = string.Empty;

    }

    public class LoginResponse

    {

        public string Message { get; set; } = string.Empty;

        public UserResponse? User { get; set; }

    }

}
