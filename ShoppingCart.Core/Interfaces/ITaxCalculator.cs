namespace ShoppingCart.Core.Interfaces
{
    public interface ITaxCalculator
    {
        decimal CalculateTax(decimal subtotal);
    }
}