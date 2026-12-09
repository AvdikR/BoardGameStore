namespace BoardGameStore.Domain.Carts;

public sealed class CartItem
{
    public Guid Id { get; }
    public Guid ProductId { get; }
    public int Quantity { get; private set; }

    internal CartItem(Guid productId, int quantity)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException("Product identifier cannot be empty.", nameof(productId));
        }

        RequirePositiveQuantity(quantity);

        Id = Guid.NewGuid();
        ProductId = productId;
        Quantity = quantity;
    }

    internal void ChangeQuantity(int quantity)
    {
        RequirePositiveQuantity(quantity);
        Quantity = quantity;
    }

    private static void RequirePositiveQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }
    }
}
