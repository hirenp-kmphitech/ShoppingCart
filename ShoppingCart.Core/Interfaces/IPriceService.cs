using ShoppingCart.Core.Domain;

namespace ShoppingCart.Core.Interfaces
{
    public interface IPriceService
    {
        Task<Product> GetProductWithPriceAsync(string productName);
    }
} 