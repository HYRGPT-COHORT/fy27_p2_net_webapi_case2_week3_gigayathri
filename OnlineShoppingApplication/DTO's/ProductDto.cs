
namespace OnlineShoppingApplication.DTO_s
{
    public class ProductResponse
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public decimal Price { get; set; }
        public int AvailableQuantity { get; set; }
        public string? ProductUrl { get; set; }
    }
    
}
