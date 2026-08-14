using System.ComponentModel.DataAnnotations;

namespace OnlineShoppingApplication.DTO_s
{
    public sealed class CreateOrderDetailRequest
    {
     
            [Range(1, int.MaxValue)]
            public int ProductId { get; set; }

            [Range(1, 1000)]
            public int Quantity { get; set; }
    }

}
