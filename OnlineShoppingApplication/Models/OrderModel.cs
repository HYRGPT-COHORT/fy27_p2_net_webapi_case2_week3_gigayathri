

using OnlineShoppingApplication.DTO_s;
using System.ComponentModel.DataAnnotations;

namespace OnlineShoppingApplication.Models;

public class OrderModel
{
    [Key]
    public int OrderId { get; set; }

    public int UserId { get; set; }
    public DateTime OrderDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", "999999999")]
    public decimal TotalAmount { get; set; }

    public UserModel? User { get; set; }

    public ICollection<OrderDetailsModel> OrderDetails { get; set; } = new List<OrderDetailsModel>();
}
