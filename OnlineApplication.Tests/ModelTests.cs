
using System.ComponentModel.DataAnnotations;

using OnlineShoppingApplication.Models;

namespace OnlineShoppingApplication.Tests

{

    public class ModelTests

    {

        [Test]

        public void Product_ValidData_ShouldPassValidation()

        {

            var product = new ProductModel

            {

                ProductId = 1,

                ProductName = "Laptop",

                Description = "Dell Laptop",

                CategoryId = 1,

                Price = 50000,

                AvailableQuantity = 10

            };

            var context = new ValidationContext(product);

            var results = new List<ValidationResult>();


            bool isValid = Validator.TryValidateObject(product,context,results,true);


            Assert.That(isValid, Is.True);

        }

        [Test]

        public void Product_InvalidPrice_ShouldFailValidation()

        {


            var product = new ProductModel

            {

                ProductId = 1,

                ProductName = "Laptop",

                Description = "Dell Laptop",

                CategoryId = 1,

                Price = 0,

                AvailableQuantity = 10

            };

            var context = new ValidationContext(product);

            var results = new List<ValidationResult>();


            bool isValid = Validator.TryValidateObject(product, context, results, true);


            Assert.That(isValid, Is.False);

        }

        [Test]

        public void CartItem_ValidQuantity_ShouldPassValidation()

        {

            var cartItem = new CartItemModel

            {

                CartItemModelId = 1,

                UserId = 1,

                ProductId = 10,

                Quantity = 2

            };

            var context = new ValidationContext(cartItem);

            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(cartItem, context, results, true);


            Assert.That(isValid, Is.True);

        }


        [Test]

        public void CartItem_ZeroQuantity_ShouldFailValidation()

        {

            var cartItem = new CartItemModel

            {

                CartItemModelId = 1,

                UserId = 1,

                ProductId = 10,

                Quantity = 0

            };

            var context = new ValidationContext(cartItem);

            var results = new List<ValidationResult>();


            bool isValid = Validator.TryValidateObject(cartItem, context, results, true);

            Assert.That(isValid, Is.False);

        }

    }

}
