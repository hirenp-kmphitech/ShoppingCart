using ShoppingCart.Core.Domain;
using Xunit;

namespace ShoppingCart.UnitTests.Domain
{
    public class ProductTests
    {
        [Fact]
        public void Constructor_WithValidName_CreatesProduct()
        {
            // Act
            var product = new Product("test");

            // Assert
            Assert.Equal("test", product.Name);
            Assert.Equal(0m, product.Price);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Constructor_WithInvalidName_ThrowsException(string invalidName)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Product(invalidName));
        }

        [Fact]
        public void SetPrice_WithValidPrice_UpdatesPrice()
        {
            // Arrange
            var product = new Product("test");

            // Act
            product.SetPrice(10.99m);

            // Assert
            Assert.Equal(10.99m, product.Price);
        }

        [Fact]
        public void SetPrice_WithNegativePrice_ThrowsException()
        {
            // Arrange
            var product = new Product("test");

            // Act & Assert
            Assert.Throws<ArgumentException>(() => product.SetPrice(-1));
        }

        [Fact]
        public void Equals_WithSameNameDifferentCase_ReturnsTrue()
        {
            // Arrange
            var product1 = new Product("Test");
            var product2 = new Product("test");

            // Act & Assert
            Assert.Equal(product1, product2);
        }

        [Fact]
        public void Dictionary_WithSameProductName_UpdatesExistingItem()
        {
            // Arrange
            var dict = new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase);
            var product1 = new Product("Cornflakes");
            var product2 = new Product("cornflakes");  // Same name, different case

            // Act
            dict["cornflakes"] = product1;
            dict["Cornflakes"] = product2;

            // Assert
            Assert.Single(dict); 
            Assert.True(dict["cornflakes"].Equals(product2));  // Should use our equality implementation
        }


        [Fact]
        public void DictionaryOperations_WithDifferentCase_WorksCorrectly()
        {
            // Arrange
            var dict = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            var product1 = new Product("Cornflakes");
            product1.SetPrice(2.99m);
            var product2 = new Product("cornflakes");
            product2.SetPrice(2.99m);

            // Act
            dict[product1.Name] = product1.Price;
            var price = dict[product2.Name];  // This works because of case-insensitive string comparison

            // Assert
            Assert.Equal(product1.Price, price);
            Assert.Single(dict); 
        }
    }
} 