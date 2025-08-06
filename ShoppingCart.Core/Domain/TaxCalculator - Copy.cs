using ShoppingCart.Core.Interfaces;

namespace ShoppingCart.Core.Domain
{
    public class BuyXGetYFreeDiscountCalculator
    {
        private readonly int _x, _y;
        public BuyXGetYFreeDiscountCalculator(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public decimal CalculateDiscount(IEnumerable<CartItem> items, decimal subtotal)
        {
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
