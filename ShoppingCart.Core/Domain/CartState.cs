using ShoppingCart.Core.Interfaces;

namespace ShoppingCart.Core.Domain
{
    /// <summary>
    /// Represents the current state of a shopping cart including items and totals.
    /// Handles case-insensitive product names and maintains running totals.
    /// </summary>
    public class CartState
    {
        private readonly Dictionary<string, CartItem> _items;
        private readonly ITaxCalculator _taxCalculator;
        private readonly IDiscountCalculator _discountCalculator;

        public CartState(ITaxCalculator taxCalculator, IDiscountCalculator discountCalculator)
        {
            _items = new Dictionary<string, CartItem>(StringComparer.OrdinalIgnoreCase);
            _taxCalculator = taxCalculator ?? throw new ArgumentNullException(nameof(taxCalculator));
            _discountCalculator = discountCalculator ?? throw new ArgumentNullException(nameof(discountCalculator));
        }

        public IReadOnlyDictionary<string, CartItem> Items => _items;
        public decimal Subtotal { get; private set; }
        public decimal DiscountTotal { get; private set; }
        public decimal Tax { get; private set; }
        public decimal Total { get; private set; }

        internal void AddOrUpdateItem(string productName, CartItem item)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name cannot be empty", nameof(productName));
            
            _items[productName] = item ?? throw new ArgumentNullException(nameof(item));
        }

        internal bool RemoveItem(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name cannot be empty", nameof(productName));

            return _items.Remove(productName);
        }

        internal void UpdateTotals(decimal subtotal)
        {
            Subtotal = subtotal;
            DiscountTotal = _discountCalculator.CalculateDiscount(_items.Values, subtotal);
            var subtotalAfterDiscount = subtotal - DiscountTotal;
            Tax = _taxCalculator.CalculateTax(subtotalAfterDiscount);
            Total = subtotalAfterDiscount + Tax;
        }

        public CartItem? GetItem(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                return null;

            return _items.TryGetValue(productName, out var item) ? item : null;
        }
    }
} 