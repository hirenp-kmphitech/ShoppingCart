using Moq;
using ShoppingCart.Core.Domain;
using ShoppingCart.Core.Interfaces;
using ShoppingCart.Core.Services;
using Xunit;

namespace ShoppingCart.UnitTests.Services
{
    public class CartServiceTests
    {
        private readonly Mock<IPriceService> _priceServiceMock;
        private readonly ITaxCalculator _taxCalculator;
        private readonly IDiscountCalculator _discountCalculator;
        private readonly CartService _cartService;
        private const decimal TAX_RATE = 0.125m; // 12.5%

        public CartServiceTests()
        {
            _priceServiceMock = new Mock<IPriceService>();
            _taxCalculator = new TaxCalculator(TAX_RATE);
            _discountCalculator = new DiscountCalculator(2, 1); // Buy 2 Get 1 Free
            _cartService = new CartService(_priceServiceMock.Object, _taxCalculator, _discountCalculator);
        }

        private Product CreateProduct(string name, decimal price)
        {
            var product = new Product(name);
            product.SetPrice(price);
            return product;
        }

        private void SetupProduct(string name, decimal price)
        {
            var product = CreateProduct(name, price);
            _priceServiceMock.Setup(x => x.GetProductWithPriceAsync(name))
                           .ReturnsAsync(product);
        }

        [Fact]
        public async Task AddProduct_WithValidQuantity_UpdatesCartState()
        {
            // Arrange
            SetupProduct("cornflakes", 2.52m);

            // Act
            await _cartService.AddProductAsync("cornflakes", 2);

            // Assert
            var cartState = _cartService.GetCartState();
            Assert.Equal(5.04m, cartState.Subtotal);
            Assert.Equal(0m, cartState.DiscountTotal); // No discount for 2 items
            Assert.Equal(0.63m, cartState.Tax);
            Assert.Equal(5.67m, cartState.Total);
            Assert.Equal(2, cartState.Items["cornflakes"].Quantity);
        }

        [Fact]
        public async Task AddProduct_WithThreeItems_AppliesDiscount()
        {
            // Arrange
            SetupProduct("cornflakes", 2.52m);

            // Act
            await _cartService.AddProductAsync("cornflakes", 3);

            // Assert
            var cartState = _cartService.GetCartState();
            Assert.Equal(7.56m, cartState.Subtotal); // 3 * 2.52
            Assert.Equal(2.52m, cartState.DiscountTotal); // 1 free item
            Assert.Equal(0.63m, cartState.Tax); // (7.56 - 2.52) * 0.125
            Assert.Equal(5.67m, cartState.Total); // (7.56 - 2.52) + 0.63
            Assert.Equal(3, cartState.Items["cornflakes"].Quantity);
        }

        [Fact]
        public async Task AddMultipleProducts_CalculatesTotalsCorrectly()
        {
            // Arrange
            SetupProduct("cornflakes", 2.52m);
            SetupProduct("weetabix", 9.98m);

            // Act
            await _cartService.AddProductAsync("cornflakes", 3); // Will get 1 free
            await _cartService.AddProductAsync("weetabix", 3); // Will get 1 free

            // Assert
            var cartState = _cartService.GetCartState();
            var expectedSubtotal = (3 * 2.52m) + (3 * 9.98m); // 37.50
            var expectedDiscount = 2.52m + 9.98m; // One free of each
            var expectedTaxableAmount = expectedSubtotal - expectedDiscount;
            var expectedTax = Math.Round(expectedTaxableAmount * TAX_RATE, 2);
            var expectedTotal = expectedTaxableAmount + expectedTax;

            Assert.Equal(37.50m, cartState.Subtotal);
            Assert.Equal(12.50m, cartState.DiscountTotal);
            Assert.Equal(3.13m, cartState.Tax);
            Assert.Equal(28.13m, cartState.Total);
            Assert.Equal(3, cartState.Items["cornflakes"].Quantity);
            Assert.Equal(3, cartState.Items["weetabix"].Quantity);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task AddProduct_WithInvalidQuantity_ThrowsException(int invalidQuantity)
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _cartService.AddProductAsync("cornflakes", invalidQuantity));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task AddProduct_WithInvalidProductName_ThrowsException(string invalidName)
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _cartService.AddProductAsync(invalidName, 1));
        }

        [Fact]
        public async Task UpdateQuantity_WithValidProduct_UpdateCartState()
        {
            //Arrange
            var cornflakes = new Product("cornflakes");
            cornflakes.SetPrice(2.52m);

            _priceServiceMock.Setup(x => x.GetProductWithPriceAsync("cornflakes")).ReturnsAsync(cornflakes);

            await _cartService.AddProductAsync("cornflakes", 2);

            //Act
            var result = await _cartService.UpdateCartAsync("cornflakes", 3);
            var state = _cartService.GetCartState();

            //Assert
            Assert.True(result);
            Assert.Equal(3, state.Items["cornflakes"].Quantity);
            Assert.Equal(7.56m, state.Subtotal);
            Assert.Equal(0.63m, state.Tax);
            Assert.Equal(5.67m, state.Total);
        }

        [Fact]
        public async Task UpdateCart_WithInvalidProduct_ReturnFalse()
        {
            //Arrange
            var result = await _cartService.UpdateCartAsync("test", 3);

            Assert.False(result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task UpdateCart_WithInvalidQuantity_ThrowException(int invalidQuantity)
        {
            //Arrange
            await Assert.ThrowsAsync<ArgumentException>(() => _cartService.UpdateCartAsync("cornflakes", invalidQuantity));
        }

        [Fact]
        public async Task RemoveProduct_WithExistingProduct_RemoveProductFromCart()
        {
            //Arrange
            var cornflakes = new Product("cornflakes");
            cornflakes.SetPrice(2.52m);

            _priceServiceMock.Setup(x => x.GetProductWithPriceAsync("cornflakes")).ReturnsAsync(cornflakes);

            await _cartService.AddProductAsync("cornflakes", 2);

            //Act
            var result = _cartService.RemoveProduct("cornflakes");
            var cartState = _cartService.GetCartState();

            //Assert
            Assert.True(result);
            Assert.Equal(0, cartState.Subtotal);
            Assert.Equal(0, cartState.Total);
            Assert.Equal(0, cartState.Tax);
            Assert.False(cartState.Items.ContainsKey("cornflakes"));
        }

        [Fact]
        public void RemoveProduct_WithNonExistingProduct_ReturnsFalse()
        {
            // Act
            var result = _cartService.RemoveProduct("nonexistent");

            // Assert
            Assert.False(result);
            var cartState = _cartService.GetCartState();
            Assert.Equal(0, cartState.Items.Count);
        }

        [Fact]
        public async Task UpdateQuantity_WithRoundingEdgeCase_CalculatesCorrectTax()
        {
            // Arrange
            var product = new Product("product");
            product.SetPrice(9.99m);  // Price that might cause rounding issues

            _priceServiceMock.Setup(x => x.GetProductWithPriceAsync("product"))
                           .ReturnsAsync(product);

            // Act
            await _cartService.AddProductAsync("product", 3);

            // Assert
            var cartState = _cartService.GetCartState();
            Assert.Equal(29.97m, cartState.Subtotal);
            Assert.Equal(9.99m, cartState.DiscountTotal); // 1 free item
            var taxableAmount = cartState.Subtotal - cartState.DiscountTotal;
            Assert.Equal(2.50m, cartState.Tax);  // (29.97 - 9.99) * 0.125 = 2.4975, rounds to 2.50
            Assert.Equal(22.48m, cartState.Total); // (29.97 - 9.99) + 2.50
        }
    }
}