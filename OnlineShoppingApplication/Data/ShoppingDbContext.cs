using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Data
{
    public class ShoppingDbContext : DbContext
    {
        public ShoppingDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<UserModel> Users { get; set; }
        public DbSet<CategoryModel> Categories { get; set; }
        public DbSet<ProductModel> Products { get; set; }
        public DbSet<CartItemModel> CartItems { get; set; }
        public DbSet<OrderModel> Orders { get; set; } = null!;
        public DbSet<OrderDetailsModel> OrderDetails { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<CategoryModel>().HasData(
                new CategoryModel
                {
                    CategoryId=1,
                    CategoryName= "Home & Kitchen"

                },new CategoryModel
                {
                    CategoryId = 2,
                    CategoryName = "Toys & Games"

                },new CategoryModel
                {
                    CategoryId = 3,
                    CategoryName = "Health & Wellness"

                },new CategoryModel
                {
                    CategoryId = 4,
                    CategoryName = "Fashion"

                });
            modelBuilder.Entity<ProductModel>().HasData(
    new ProductModel
    {
        ProductId = 1,
        ProductName = "Non-Stick Frying Pan",
        Description = "Durable non-stick frying pan for everyday cooking.",
        Price = 2499,
        CategoryId = 1,
        AvailableQuantity = 228,
        ProductUrl = "https://example.com/demo/7f3a2c9b"
    },
    new ProductModel
    {
        ProductId = 2,
        ProductName = "Stainless Steel Water Bottle",
        Description = "Insulated bottle keeps drinks hot or cold for hours.",
        Price = 1999,
        CategoryId = 1,
        AvailableQuantity = 414,
        ProductUrl = "https://example.com/demo/7f3abcskbd"
    },
    new ProductModel
    {
        ProductId = 3,
        ProductName = "Building Blocks Set",
        Description = "Creative building blocks set for children ages 5+.",
        Price = 2999,
        CategoryId = 2,
        AvailableQuantity = 212,
        ProductUrl = "https://example.com/demo/2161gvwdgwq7"
    },
    new ProductModel
    {
        ProductId = 4,
        ProductName = "Remote Control Car",
        Description = "Fast and fun remote control car with rechargeable battery.",
        Price = 3999,
        CategoryId = 2,
        AvailableQuantity = 500,
        ProductUrl = "https://example.com/demo/9he2ub231"
    },
    new ProductModel
    {
        ProductId = 5,
        ProductName = "Vitamin C Serum",
        Description = "Brightening serum for daily skincare routine.",
        Price = 1599,
        CategoryId = 3,
        AvailableQuantity = 205,
        ProductUrl = "https://example.com/7f3a2c9b"
    },
    new ProductModel
    {
        ProductId = 6,
        ProductName = "Yoga Mat",
        Description = "Comfortable non-slip yoga mat for home workouts.",
        Price = 2299,
        CategoryId = 3,
        AvailableQuantity = 150,
        ProductUrl = "https://example.com/8bjg346g"
    },
    new ProductModel
    {
        ProductId = 7,
        ProductName = "Men's Casual Shirt",
        Description = "Soft cotton casual shirt for everyday wear.",
        Price = 3499,
        CategoryId = 4,
        AvailableQuantity = 300,
        ProductUrl = "https://example.com/2ftf46"
    },
    new ProductModel
    {
        ProductId = 8,
        ProductName = "Women's Handbag",
        Description = "Stylish handbag suitable for work and casual outings.",
        Price = 4999,
        CategoryId = 4,
        AvailableQuantity=220,
        ProductUrl = "https://example.com/9j8"
    });
        
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CartItemModel>()
                .HasIndex(cartItem => new
                {
                    cartItem.UserId,
                    cartItem.ProductId
                })
                .IsUnique();

         modelBuilder.Entity<OrderDetailsModel>()
        .HasOne(detail => detail.Order)
        .WithMany(order => order.OrderDetails)
        .HasForeignKey(detail => detail.OrderId)
        .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
