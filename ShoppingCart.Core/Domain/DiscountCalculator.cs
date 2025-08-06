using ShoppingCart.Core.Interfaces;

namespace ShoppingCart.Core.Domain
{
    public class DiscountCalculator : IDiscountCalculator
    {
        private readonly int _x;
        private readonly int _y;

        public DiscountCalculator(int x, int y)
        {
            if (x <= 0) throw new ArgumentException("X must be greater than zero", nameof(x));
            if (y <= 0) throw new ArgumentException("Y must be greater than zero", nameof(y));
            
            _x = x;
            _y = y;
        }

        public decimal CalculateDiscount(IEnumerable<CartItem> items, decimal subtotal)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));
            
            var totalDiscount = 0m;
            foreach (var group in items.GroupBy(i => i.Product.Name))
            {
                var qty = group.Sum(i => i.Quantity);
                var freeCount = (qty / (_x + _y)) * _y;
                if (freeCount > 0)
                {
                    var unitPrice = group.First().Product.Price;
                    totalDiscount += unitPrice * freeCount;
                }
            }
            return Math.Round(totalDiscount, 2, MidpointRounding.AwayFromZero);
        }
    }
} 