
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShoppingApplication.Data;
using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.DTO_s;

public sealed class PlaceOrderRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "UserId must be greater than zero.")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Payment method is required.")]
    [RegularExpression("^(CreditCard|CashOnDelivery)$",
        ErrorMessage = "Payment method must be CreditCard or CashOnDelivery.")]
    public string PaymentMethod { get; set; } = string.Empty;

    [Required(ErrorMessage = "Order items are required.")]
    [MinLength(1, ErrorMessage = "At least one order item is required.")]
    public List<PlaceOrderItemRequest> Items { get; set; } = new();
}

public sealed class PlaceOrderItemRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "ProductId must be greater than zero.")]
    public int ProductId { get; set; }

    [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000.")]
    public int Quantity { get; set; }
}

public sealed class OrderResponse
{
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public DateTime OrderDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public List<OrderItemResponse> Items { get; set; } = new();
}

public sealed class OrderItemResponse
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public sealed class CheckoutResponse
{
    public int UserId { get; set; }
    public int ItemCount { get; set; }
    public decimal TotalAmount { get; set; }
    public List<CheckoutItemResponse> Items { get; set; } = new();
}

public sealed class CheckoutItemResponse
{
    public int CartItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class OrderDetailModel
{
    [Key]
    public int OrderDetailId { get; set; }

    public int OrderId { get; set; }
    public int ProductId { get; set; }

    [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000.")]
    public int Quantity { get; set; }

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal Price { get; set; }

    [ForeignKey(nameof(OrderId))]
    public OrderModel? Order { get; set; }

    [ForeignKey(nameof(ProductId))]
    public ProductModel? Product { get; set; }
}
