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
        private readonly CartService _cartService;

        public CartServiceTests()
        {
            _priceServiceMock = new Mock<IPriceService>();
            _cartService = new CartService(_priceServiceMock.Object);
        }

        [Fact]
        public async Task AddProduct_WithValidQuantity_UpdatesCartState()
        {
            // Arrange
            var cornflakes = new Product("cornflakes");
            cornflakes.SetPrice(2.52m);

            _priceServiceMock.Setup(x => x.GetProductWithPriceAsync("cornflakes"))
                           .ReturnsAsync(cornflakes);
            
            // Act
            await _cartService.AddProductAsync("cornflakes", 2);

            // Assert
            var cartState = _cartService.GetCartState();
            Assert.Equal(5.04m, cartState.Subtotal);
            Assert.Equal(0.63m, cartState.Tax);
            Assert.Equal(5.67m, cartState.Total);
            Assert.Equal(2, cartState.Items["cornflakes"].Quantity);
        }

        [Fact]
        public async Task AddMultipleProducts_CalculatesTotalsCorrectly()
        {
            // Arrange
            var cornflakes = new Product("cornflakes");
            cornflakes.SetPrice(2.52m);
            
            var weetabix = new Product("weetabix");
            weetabix.SetPrice(9.98m);

            _priceServiceMock.Setup(x => x.GetProductWithPriceAsync(It.IsAny<string>()))
                           .ReturnsAsync((string name) => name == "cornflakes" ? cornflakes : weetabix);
            
            // Act
            await _cartService.AddProductAsync("cornflakes", 2);
            await _cartService.AddProductAsync("weetabix", 1);

            // Assert
            var cartState = _cartService.GetCartState();
            Assert.Equal(15.02m, cartState.Subtotal);
            Assert.Equal(1.88m, cartState.Tax);
            Assert.Equal(16.90m, cartState.Total);
            Assert.Equal(2, cartState.Items["cornflakes"].Quantity);
            Assert.Equal(1, cartState.Items["weetabix"].Quantity);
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
    }
} 