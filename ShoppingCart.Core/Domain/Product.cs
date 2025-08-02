namespace ShoppingCart.Core.Domain
{
    /// <summary>
    /// Represents a product in the shopping system with name and price.
    /// Implements case-insensitive equality based on product name.
    /// </summary>
    public sealed class Product : IEquatable<Product>
    {
        public Product(string name)
        {
            Name = string.IsNullOrWhiteSpace(name) 
                ? throw new ArgumentException("Product name cannot be empty", nameof(name))
                : name.Trim();
        }

        public string Name { get; }
        public decimal Price { get; private set; }

        public void SetPrice(decimal price)
        {
            if (price < 0)
                throw new ArgumentException("Price cannot be negative", nameof(price));
            Price = price;
        }

        public bool Equals(Product? other) => 
            other is not null && 
            string.Equals(Name, other.Name, StringComparison.OrdinalIgnoreCase);
    }
} 