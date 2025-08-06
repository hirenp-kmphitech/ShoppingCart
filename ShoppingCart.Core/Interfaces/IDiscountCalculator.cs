using ShoppingCart.Core.Domain;

namespace ShoppingCart.Core.Interfaces
{
    public interface IDiscountCalculator
    {
        decimal CalculateDiscount(IEnumerable<CartItem> items, decimal subtotal);
    }
} 