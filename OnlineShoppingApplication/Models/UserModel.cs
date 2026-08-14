using System.ComponentModel.DataAnnotations;

namespace OnlineShoppingApplication.Models
{
    public class UserModel
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        [MinLength(3)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [MinLength(6)]
        public string Password { get; set; }
        [Required]
        [Phone]
        public string Mobile { get; set; }
    }
}
