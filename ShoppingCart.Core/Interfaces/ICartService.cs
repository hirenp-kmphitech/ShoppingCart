using ShoppingCart.Core.Domain;

namespace ShoppingCart.Core.Interfaces
{
    /// <summary>
    /// Manages shopping cart operations including product addition and total calculations.
    /// Applies 12.5% tax rate to all purchases.
    /// </summary>
    public interface ICartService
    {
        /// <summary>
        /// Adds a product to the cart with the specified quantity.
        /// </summary>
        Task AddProductAsync(string productName, int quantity);

        /// <summary>
        /// Updates a product to the cart with the updated quantity.
        /// </summary>
        Task<bool> UpdateCartAsync(string productName, int quantity);

        /// <summary>
        /// Remove a product from cart.
        /// </summary>
        bool RemoveProduct(string productName);

        /// <summary>
        /// Gets the current state of the shopping cart.
        /// </summary>
        /// <returns>Current cart state including items and totals.</returns>
        CartState GetCartState();
    }
} 