using System.ComponentModel.DataAnnotations;

namespace OnlineShoppingApplication.DTO_s
{
    public sealed class CreateOrderRequest
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        [Required]
        public string PaymentMethod { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public List<CreateOrderDetailRequest> OrderDetails { get; set; } = [];
    }

}
