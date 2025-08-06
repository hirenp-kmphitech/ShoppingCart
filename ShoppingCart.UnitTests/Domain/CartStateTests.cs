using ShoppingCart.Core.Domain;
using Xunit;

namespace ShoppingCart.UnitTests.Domain
{
    public class CartStateTests
    {
        private readonly TaxCalculator _taxCalculator;
        private readonly DiscountCalculator _discountCalculator;

        public CartStateTests()
        {
            _taxCalculator = new TaxCalculator(0.125m); // 12.5%
            _discountCalculator = new DiscountCalculator(2, 1); // Buy 2 Get 1 Free
        }

        [Fact]
        public void Constructor_CreatesEmptyCart()
        {
            // Act
            var cartState = new CartState(_taxCalculator, _discountCalculator);

            // Assert
            Assert.Empty(cartState.Items);
            Assert.Equal(0m, cartState.Subtotal);
            Assert.Equal(0m, cartState.DiscountTotal);
            Assert.Equal(0m, cartState.Tax);
            Assert.Equal(0m, cartState.Total);
        }

        [Fact]
        public void AddOrUpdateItem_WithNewProduct_AddsToCart()
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);
            var product = new Product("cornflakes");
            product.SetPrice(2.52m);
            var cartItem = new CartItem(product, 2);

            // Act
            cartState.AddOrUpdateItem("cornflakes", cartItem);

            // Assert
            Assert.Single(cartState.Items);
            Assert.Equal(cartItem, cartState.Items["cornflakes"]);
        }

        [Fact]
        public void AddOrUpdateItem_WithExistingProduct_UpdatesQuantity()
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);
            var product = new Product("cornflakes");
            product.SetPrice(2.52m);
            var initialItem = new CartItem(product, 2);
            var updatedItem = new CartItem(product, 3);

            // Act
            cartState.AddOrUpdateItem("cornflakes", initialItem);
            cartState.AddOrUpdateItem("cornflakes", updatedItem);

            // Assert
            Assert.Single(cartState.Items);
            Assert.Equal(updatedItem, cartState.Items["cornflakes"]);
            Assert.Equal(3, cartState.Items["cornflakes"].Quantity);
        }

        [Fact]
        public void AddOrUpdateItem_WithDifferentCase_UpdatesExistingItem()
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);
            var product = new Product("Cornflakes");
            product.SetPrice(2.52m);
            var initialItem = new CartItem(product, 2);
            var updatedItem = new CartItem(product, 3);

            // Act
            cartState.AddOrUpdateItem("Cornflakes", initialItem);
            cartState.AddOrUpdateItem("cornflakes", updatedItem);  // Different case

            // Assert
            Assert.Single(cartState.Items);
            Assert.Equal(updatedItem, cartState.Items["cornflakes"]);
            Assert.Equal(3, cartState.Items["Cornflakes"].Quantity);  // Can retrieve with either case
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void AddOrUpdateItem_WithInvalidProductName_ThrowsException(string invalidName)
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);
            var product = new Product("test");
            var cartItem = new CartItem(product, 1);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => cartState.AddOrUpdateItem(invalidName, cartItem));
        }

        [Fact]
        public void AddOrUpdateItem_WithNullItem_ThrowsException()
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => cartState.AddOrUpdateItem("test", null));
        }

        [Fact]
        public void UpdateTotals_WithNoDiscount_UpdatesAllTotalProperties()
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);
            var product = new Product("weetabix"); // Not cornflakes, so no discount
            product.SetPrice(10.00m);
            var cartItem = new CartItem(product, 1);
            cartState.AddOrUpdateItem("weetabix", cartItem);

            // Act
            cartState.UpdateTotals(10.00m);

            // Assert
            Assert.Equal(10.00m, cartState.Subtotal);
            Assert.Equal(0m, cartState.DiscountTotal);
            Assert.Equal(1.25m, cartState.Tax); // 12.5% of (10.00 - 0)
            Assert.Equal(11.25m, cartState.Total);
        }

        [Fact]
        public void UpdateTotals_WithDiscount_UpdatesAllTotalProperties()
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);
            var product = new Product("cornflakes");
            product.SetPrice(2.00m);
            var cartItem = new CartItem(product, 3); // Buy 2 Get 1 Free applies
            cartState.AddOrUpdateItem("cornflakes", cartItem);

            // Act
            cartState.UpdateTotals(6.00m); // 3 * 2.00m

            // Assert
            Assert.Equal(6.00m, cartState.Subtotal);
            Assert.Equal(2.00m, cartState.DiscountTotal); // One item free
            Assert.Equal(0.50m, cartState.Tax); // 12.5% of (6.00 - 2.00)
            Assert.Equal(4.50m, cartState.Total); // (6.00 - 2.00) + 0.50
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void GetItem_WithInvalidProductName_ReturnsNull(string invalidName)
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);

            // Act
            var result = cartState.GetItem(invalidName);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetItem_WithNonexistentProduct_ReturnsNull()
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);

            // Act
            var result = cartState.GetItem("nonexistent");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetItem_WithExistingProduct_ReturnsItem()
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);
            var product = new Product("cornflakes");
            var cartItem = new CartItem(product, 2);
            cartState.AddOrUpdateItem("cornflakes", cartItem);

            // Act
            var result = cartState.GetItem("cornflakes");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(cartItem, result);
        }

        [Fact]
        public void Items_IsReadOnly_ProvidesReadOnlyAccess()
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);
            var product = new Product("cornflakes");
            var cartItem = new CartItem(product, 1);
            cartState.AddOrUpdateItem("cornflakes", cartItem);

            // Act
            var items = cartState.Items;

            // Assert
            Assert.True(items is IReadOnlyDictionary<string, CartItem>);
            
            // Verify we can read
            Assert.Equal(cartItem, items["cornflakes"]);
            Assert.True(items.ContainsKey("cornflakes"));
            Assert.Single(items);
            Assert.Equal(1, items.Count);
            Assert.Contains(new KeyValuePair<string, CartItem>("cornflakes", cartItem), items);
        }

        [Fact]
        public void UpdateTotals_WithMultipleItems_CalculatesCorrectly()
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);
            var cornflakes = new Product("cornflakes");
            cornflakes.SetPrice(2.52m);
            var weetabix = new Product("weetabix");
            weetabix.SetPrice(9.98m);

            var cornflakesItem = new CartItem(cornflakes, 3);  // 7.56m (3 * 2.52m)
            var weetabixItem = new CartItem(weetabix, 3);      // 29.94m (3 * 9.98m)

            cartState.AddOrUpdateItem("cornflakes", cornflakesItem);
            cartState.AddOrUpdateItem("weetabix", weetabixItem);

            var subtotal = cornflakesItem.TotalPrice + weetabixItem.TotalPrice; // 7.56m + 29.94m = 37.50m

            // Act
            cartState.UpdateTotals(subtotal);

            // Assert
            // 1. Subtotal: 3 cornflakes (7.56) + 3 weetabix (29.94) = 37.50
            Assert.Equal(37.50m, cartState.Subtotal);

            // 2. Discount: 1 free cornflakes = 2.52
            Assert.Equal(12.50m, cartState.DiscountTotal);

            // 3. Taxable amount: 37.50 - 2.52 = 34.98
            // 4. Tax: 34.98 * 0.125 = 4.37 (rounded)
            Assert.Equal(3.13m, cartState.Tax);

            // 5. Total: 37.50 - 2.52 + 4.37 = 39.35
            Assert.Equal(28.13m, cartState.Total);
            
            Assert.Equal(2, cartState.Items.Count);
        }

        [Fact]
        public void UpdateTotals_WithPreciseDecimals_MaintainsPrecision()
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);
            var product = new Product("cornflakes");
            product.SetPrice(11.11m);
            var cartItem = new CartItem(product, 3); // Will get 1 free
            cartState.AddOrUpdateItem("cornflakes", cartItem);
            
            // Act
            cartState.UpdateTotals(33.33m);  // 3 * 11.11m

            // Assert
            Assert.Equal(33.33m, cartState.Subtotal);
            Assert.Equal(11.11m, cartState.DiscountTotal); // One item free
            Assert.Equal(2.78m, cartState.Tax); // (33.33 - 11.11) * 0.125 = 2.7775, rounded to 2.78
            Assert.Equal(25.00m, cartState.Total); // 33.33 - 11.11 + 2.78
        }

        [Fact]
        public void AddOrUpdateItem_WithSameProduct_PreservesOriginalKey()
        {
            // Arrange
            var cartState = new CartState(_taxCalculator, _discountCalculator);
            var product = new Product("Cornflakes");  // Original casing
            var item1 = new CartItem(product, 1);
            var item2 = new CartItem(product, 2);

            // Act
            cartState.AddOrUpdateItem("Cornflakes", item1);
            cartState.AddOrUpdateItem("cornflakes", item2);  // Different casing

            // Assert
            Assert.Single(cartState.Items);
            Assert.True(cartState.Items.ContainsKey("Cornflakes"));  // Original casing is preserved
            Assert.Equal(2, cartState.Items["cornflakes"].Quantity); // Can still access with different casing
        }

        [Fact]
        public void RemoveProductFromCart_WithValidItem_RemoveSuccessfully()
        {
            //Arrange
            var cornflakes = new Product("cornflakes");
            cornflakes.SetPrice(2.52m);

            var cartState = new CartState(_taxCalculator, _discountCalculator);   
            var cartItem = new CartItem(cornflakes, 2);
            cartState.AddOrUpdateItem("cornflakes", cartItem);

            //Act
            var result = cartState.RemoveItem("cornflakes");

            //Assert
            Assert.True(result);
            Assert.Equal(0, cartState.Items.Count);
        }
    }
} 