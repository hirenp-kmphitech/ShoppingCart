using ShoppingCart.Core.Domain;
using Xunit;

namespace ShoppingCart.UnitTests.Domain
{
    public class TaxCalculatorTests
    {
        [Theory]
        [InlineData(100, 0.125)]
        public void CalculateTax_ReturnsCorrectValue(decimal subtotal, decimal rate) {

            //arrange
            TaxCalculator taxCalculator = new TaxCalculator(rate);

            //act
            var tax = taxCalculator.CalculateTax(subtotal);

            //assert
            Assert.Equal(12.50m, tax);
        }
    }
}
