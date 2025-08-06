using ShoppingCart.Core.Interfaces;

namespace ShoppingCart.Core.Domain
{
    public class TaxCalculator: ITaxCalculator
    {
        public TaxCalculator(decimal rate) => _rate = rate;

        private readonly decimal _rate;

        public decimal CalculateTax(decimal subtotal) => Math.Round(subtotal * _rate, 2, MidpointRounding.AwayFromZero);
    }
}
