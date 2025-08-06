using ShoppingCart.Core.Domain;
using ShoppingCart.Core.Interfaces;

namespace ShoppingCart.Core.Services
{
    public class CartService : ICartService
    {
        private readonly IPriceService _priceService;
        private readonly ITaxCalculator _taxCalculator;
        private readonly IDiscountCalculator _discountCalculator;
        private readonly CartState _state;

        public CartService(
            IPriceService priceService, 
            ITaxCalculator taxCalculator,
            IDiscountCalculator discountCalculator)
        {
            _priceService = priceService ?? throw new ArgumentNullException(nameof(priceService));
            _taxCalculator = taxCalculator ?? throw new ArgumentNullException(nameof(taxCalculator));
            _discountCalculator = discountCalculator ?? throw new ArgumentNullException(nameof(discountCalculator));
            _state = new CartState(_taxCalculator, _discountCalculator);
        }

        public async Task AddProductAsync(string productName, int quantity)
        {
            ValidateProduct(productName, quantity);

            var product = await GetProductAsync(productName);
            var existingItem = _state.GetItem(productName);

            var newQuantity = existingItem?.Quantity + quantity ?? quantity;
            BuildAndSaveCart(productName, product, newQuantity);
        }

        public async Task<bool> UpdateCartAsync(string productName, int quantity)
        {
            ValidateProduct(productName, quantity);

            var existingItem = _state.GetItem(productName);
            if (existingItem == null)
                return false;

            var product = await GetProductAsync(productName);
            BuildAndSaveCart(productName, product, quantity);
            return true;
        }

        public bool RemoveProduct(string productName)
        {
            ValidateProductName(productName);

            var existingItem = _state.GetItem(productName);
            if (existingItem == null) 
                return false;

            _state.RemoveItem(productName);
            RecalculateTotals();
            return true;
        }

        public CartState GetCartState() => _state;

        private void ValidateProductName(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name cannot be empty", nameof(productName));
        }

        private void ValidateProduct(string productName, int quantity)
        {
            ValidateProductName(productName);

            if (quantity <= 0)
                throw new ArgumentException("Product quantity must be greater than zero");
        }

        private async Task<Product> GetProductAsync(string productName)
        {
            try
            {
                return await _priceService.GetProductWithPriceAsync(productName);
            }
            catch (Exception ex)
            {

                throw new InvalidOperationException($"Failed to retrieve product {productName}", ex);
            }
        }

        private void BuildAndSaveCart(string productName, Product product, int quantity)
        {
            var newItem = new CartItem(product, quantity);
            _state.AddOrUpdateItem(productName, newItem);
            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            var subtotal = Math.Round(_state.Items.Values.Sum(item => item.TotalPrice), 2, MidpointRounding.AwayFromZero);
            _state.UpdateTotals(subtotal);
        }
    }
} 