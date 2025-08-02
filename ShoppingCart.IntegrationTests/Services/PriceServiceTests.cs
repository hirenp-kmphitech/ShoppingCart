using Moq;
using Moq.Protected;
using ShoppingCart.Infrastructure.Services;
using System.Net;
using Xunit;

namespace ShoppingCart.IntegrationTests.Services
{
    public class PriceServiceTests
    {
        [Fact]
        public async Task GetProductWithPrice_ValidProduct_ReturnsProduct()
        {
            // Arrange
            var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
            mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{\"price\": 2.52}", System.Text.Encoding.UTF8, "application/json")
                });

            var client = new HttpClient(mockHttpMessageHandler.Object);
            var service = new PriceService(client);

            // Act
            var product = await service.GetProductWithPriceAsync("cornflakes");

            // Assert
            Assert.NotNull(product);
            Assert.Equal("cornflakes", product.Name);
            Assert.Equal(2.52m, product.Price);
        }

        [Fact]
        public async Task GetProductWithPrice_InvalidProduct_ThrowsException()
        {
            // Arrange
            var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
            mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.NotFound
                });

            var client = new HttpClient(mockHttpMessageHandler.Object);
            var service = new PriceService(client);

            // Act & Assert
            await Assert.ThrowsAsync<HttpRequestException>(
                () => service.GetProductWithPriceAsync("invalid-product"));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task GetProductWithPrice_EmptyProductName_ThrowsArgumentException(string productName)
        {
            // Arrange
            var client = new HttpClient();
            var service = new PriceService(client);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => service.GetProductWithPriceAsync(productName));
        }

        [Fact]
        public async Task GetProductWithPrice_InvalidPriceResponse_ThrowsException()
        {
            // Arrange
            var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
            mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{\"price\": -1}", System.Text.Encoding.UTF8, "application/json")
                });

            var client = new HttpClient(mockHttpMessageHandler.Object);
            var service = new PriceService(client);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.GetProductWithPriceAsync("cornflakes"));
        }
    }
} 