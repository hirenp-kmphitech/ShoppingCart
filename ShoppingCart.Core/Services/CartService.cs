using ShoppingCart.Core.Domain;
using ShoppingCart.Core.Interfaces;

namespace ShoppingCart.Core.Services
{
    public class CartService : ICartService
    {
        private readonly IPriceService _priceService;
        private readonly CartState _state;
        private const decimal TAX_RATE = 0.125m; // 12.5%

        public CartService(IPriceService priceService)
        {
            _priceService = priceService ?? throw new ArgumentNullException(nameof(priceService));
            _state = new CartState();
        }

        public async Task AddProductAsync(string productName, int quantity)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name cannot be empty", nameof(productName));

            if (quantity <= 0)
                throw new ArgumentException("Product quantity must be greater than zero");

            var product = await _priceService.GetProductWithPriceAsync(productName);
            var existingItem = _state.GetItem(productName);

            var newItem = existingItem != null
                ? new CartItem(product, existingItem.Quantity + quantity)
                : new CartItem(product, quantity);

            _state.AddOrUpdateItem(productName, newItem);
            RecalculateTotals();
        }

        public CartState GetCartState() => _state;

        private void RecalculateTotals()
        {
            var subtotal = Math.Round(_state.Items.Values.Sum(item => item.TotalPrice), 2);
            var tax = Math.Round(subtotal * TAX_RATE, 2);
            var total = Math.Round(subtotal + tax, 2);
            
            _state.UpdateTotals(subtotal, tax, total);
        }
    }
} 