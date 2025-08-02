using ShoppingCart.Core.Domain;
using Xunit;

namespace ShoppingCart.UnitTests.Domain
{
    public class CartStateTests
    {
        [Fact]
        public void Constructor_CreatesEmptyCart()
        {
            // Act
            var cartState = new CartState();

            // Assert
            Assert.Empty(cartState.Items);
            Assert.Equal(0m, cartState.Subtotal);
            Assert.Equal(0m, cartState.Tax);
            Assert.Equal(0m, cartState.Total);
        }

        [Fact]
        public void AddOrUpdateItem_WithNewProduct_AddsToCart()
        {
            // Arrange
            var cartState = new CartState();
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
            var cartState = new CartState();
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
            var cartState = new CartState();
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
            var cartState = new CartState();
            var product = new Product("test");
            var cartItem = new CartItem(product, 1);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => cartState.AddOrUpdateItem(invalidName, cartItem));
        }

        [Fact]
        public void AddOrUpdateItem_WithNullItem_ThrowsException()
        {
            // Arrange
            var cartState = new CartState();

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => cartState.AddOrUpdateItem("test", null));
        }

        [Fact]
        public void UpdateTotals_UpdatesAllTotalProperties()
        {
            // Arrange
            var cartState = new CartState();
            decimal subtotal = 10.00m;
            decimal tax = 1.25m;
            decimal total = 11.25m;

            // Act
            cartState.UpdateTotals(subtotal, tax, total);

            // Assert
            Assert.Equal(subtotal, cartState.Subtotal);
            Assert.Equal(tax, cartState.Tax);
            Assert.Equal(total, cartState.Total);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void GetItem_WithInvalidProductName_ReturnsNull(string invalidName)
        {
            // Arrange
            var cartState = new CartState();

            // Act
            var result = cartState.GetItem(invalidName);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetItem_WithNonexistentProduct_ReturnsNull()
        {
            // Arrange
            var cartState = new CartState();

            // Act
            var result = cartState.GetItem("nonexistent");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetItem_WithExistingProduct_ReturnsItem()
        {
            // Arrange
            var cartState = new CartState();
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
            var cartState = new CartState();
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
            var cartState = new CartState();
            var cornflakes = new Product("cornflakes");
            cornflakes.SetPrice(2.52m);
            var weetabix = new Product("weetabix");
            weetabix.SetPrice(9.98m);

            var cornflakesItem = new CartItem(cornflakes, 2);  // 5.04
            var weetabixItem = new CartItem(weetabix, 1);      // 9.98

            cartState.AddOrUpdateItem("cornflakes", cornflakesItem);
            cartState.AddOrUpdateItem("weetabix", weetabixItem);

            // Act
            cartState.UpdateTotals(15.02m, 1.88m, 16.90m);  // Subtotal, Tax (12.5%), Total

            // Assert
            Assert.Equal(15.02m, cartState.Subtotal);
            Assert.Equal(1.88m, cartState.Tax);
            Assert.Equal(16.90m, cartState.Total);
            Assert.Equal(2, cartState.Items.Count);
        }

        [Fact]
        public void UpdateTotals_WithPreciseDecimals_MaintainsPrecision()
        {
            // Arrange
            var cartState = new CartState();
            
            // Using precise decimal values that could cause rounding issues
            decimal subtotal = 33.333m;
            decimal tax = 4.167m;       // ~12.5% of subtotal
            decimal total = 37.500m;    // Rounded to 3 decimal places

            // Act
            cartState.UpdateTotals(subtotal, tax, total);

            // Assert
            Assert.Equal(33.333m, cartState.Subtotal);
            Assert.Equal(4.167m, cartState.Tax);
            Assert.Equal(37.500m, cartState.Total);
        }

        [Fact]
        public void AddOrUpdateItem_WithSameProduct_PreservesOriginalKey()
        {
            // Arrange
            var cartState = new CartState();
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
    }
} 