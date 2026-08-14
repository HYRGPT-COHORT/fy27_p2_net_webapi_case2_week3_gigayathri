using System.ComponentModel.DataAnnotations;

namespace OnlineShoppingApplication.Models
{
    public class CartItemModel
    {
        [Key]
        public int CartItemModelId { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        [Range(1,int.MaxValue)]
        public int Quantity { get; set; }
        public UserModel? User { get; set; }
        public ProductModel? Product { get; set; }
    }
}
