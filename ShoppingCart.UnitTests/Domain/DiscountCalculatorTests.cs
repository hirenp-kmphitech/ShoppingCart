using System.Collections.Generic;
using System.Linq;
using ShoppingCart.Core.Domain;
using Xunit;

namespace ShoppingCart.UnitTests.Domain
{
    public class DiscountCalculatorTests
    {
        [Fact]
        public void Buy2Get1Free_WhenAddingThreeItems_OneGetsFree()
        {
            // Arrange
            var calculator = new DiscountCalculator(x: 2, y: 1);
            var product = new Product("cornflakes");
            product.SetPrice(2.00m);
            var items = new List<CartItem>
            {
                new CartItem(product, 3)
            };
            var subtotal = items.Sum(i => i.TotalPrice); // 3 * 2.00m = 6.00m

            // Act
            var discount = calculator.CalculateDiscount(items, subtotal);

            // Assert
            Assert.Equal(2.00m, discount); // 1 free = price of one item
        }

        [Fact]
        public void Buy2Get1Free_WhenAddingTwoItems_NoDiscount()
        {
            // Arrange
            var calculator = new DiscountCalculator(2, 1);
            var product = new Product("cornflakes");
            product.SetPrice(2.00m);
            var items = new[] { new CartItem(product, 2) };
            
            // Act
            var discount = calculator.CalculateDiscount(items, 4.00m);
            
            // Assert
            Assert.Equal(0m, discount);
        }

        [Fact]
        public void Buy2Get1Free_WhenAddingFourItems_OnlyOneFree()
        {
            // Arrange
            var calculator = new DiscountCalculator(2, 1);
            var product = new Product("cornflakes");
            product.SetPrice(2.00m);
            var items = new[] { new CartItem(product, 4) };
            
            // Act
            var discount = calculator.CalculateDiscount(items, 8.00m);
            
            // Assert
            Assert.Equal(2.00m, discount);
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(1, 0)]
        [InlineData(-1, 1)]
        [InlineData(1, -1)]
        public void Constructor_WithInvalidParameters_ThrowsArgumentException(int x, int y)
        {
            Assert.Throws<ArgumentException>(() => new DiscountCalculator(x, y));
        }

        [Fact]
        public void CalculateDiscount_WithNullItems_ThrowsArgumentNullException()
        {
            var calculator = new DiscountCalculator(2, 1);
            Assert.Throws<ArgumentNullException>(() => calculator.CalculateDiscount(null!, 0m));
        }

        [Fact]
        public void Buy2Get1Free_WithMultipleProducts_CalculatesDiscountSeparately()
        {
            // Arrange
            var calculator = new DiscountCalculator(2, 1);
            var cornflakes = new Product("cornflakes");
            cornflakes.SetPrice(2.00m);
            var milk = new Product("milk");
            milk.SetPrice(3.00m);
            var items = new List<CartItem>
            {
                new CartItem(cornflakes, 3),
                new CartItem(milk, 3)
            };
            var subtotal = items.Sum(i => i.TotalPrice); // (3 * 2.00m) + (3 * 3.00m) = 15.00m

            // Act
            var discount = calculator.CalculateDiscount(items, subtotal);

            // Assert
            Assert.Equal(5.00m, discount); // 1 free cornflakes (2.00m) + 1 free milk (3.00m)
        }
    }
} 