namespace ShoppingCart.Core.Domain
{
    public class CartItem
    {
        public CartItem(Product product, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Product quantity must be greater than zero");

            Product = product ?? throw new ArgumentNullException(nameof(product));
            Quantity = quantity;
        }

        public Product Product { get; }
        public int Quantity { get; }
        public decimal TotalPrice => Quantity * Product.Price;
    }
}