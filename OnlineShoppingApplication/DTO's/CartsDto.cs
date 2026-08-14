
using System.ComponentModel.DataAnnotations;

namespace OnlineShoppingApplication.DTO_s;

public sealed class AddCartItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "UserId must be greater than zero.")]
    public int UserId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "ProductId must be greater than zero.")]
    public int ProductId { get; set; }

    [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000.")]
    public int Quantity { get; set; }
}

public sealed class UpdateCartItemRequest
{
    [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000.")]
    public int Quantity { get; set; }
}

public sealed class CartItemResponse
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }
}

public sealed class CartResponse
{
    public int UserId { get; set; }

    public int ItemCount { get; set; }

    public decimal TotalAmount { get; set; }

    public List<CartItemResponse> Items { get; set; } = new();
}
