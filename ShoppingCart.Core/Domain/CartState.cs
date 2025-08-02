namespace ShoppingCart.Core.Domain
{
    /// <summary>
    /// Represents the current state of a shopping cart including items and totals.
    /// Handles case-insensitive product names and maintains running totals.
    /// </summary>
    public class CartState
    {
        private readonly Dictionary<string, CartItem> _items;

        public CartState()
        {
            _items = new Dictionary<string, CartItem>(StringComparer.OrdinalIgnoreCase);
        }

        public IReadOnlyDictionary<string, CartItem> Items => _items;
        public decimal Subtotal { get; private set; }
        public decimal Tax { get; private set; }
        public decimal Total { get; private set; }

        internal void AddOrUpdateItem(string productName, CartItem item)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name cannot be empty", nameof(productName));
            
            _items[productName] = item ?? throw new ArgumentNullException(nameof(item));
        }

        internal void UpdateTotals(decimal subtotal, decimal tax, decimal total)
        {
            Subtotal = subtotal;
            Tax = tax;
            Total = total;
        }

        public CartItem? GetItem(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                return null;

            return _items.TryGetValue(productName, out var item) ? item : null;
        }
    }
} 