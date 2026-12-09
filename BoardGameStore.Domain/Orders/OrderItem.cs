using BoardGameStore.Domain.ValueObjects;

namespace BoardGameStore.Domain.Orders;

public sealed class OrderItem
{
    public Guid Id { get; }
    public Guid ProductId { get; }
    public string ProductName { get; }
    public Price UnitPrice { get; }
    public int Quantity { get; }
    public Price LineTotal => UnitPrice.Multiply(Quantity);

    private OrderItem()
    {
        ProductName = null!;
        UnitPrice = null!;
    }

    public OrderItem(Guid productId, string productName, Price unitPrice, int quantity)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException("Product identifier cannot be empty.", nameof(productId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(productName);
        ArgumentNullException.ThrowIfNull(unitPrice);

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        Id = Guid.NewGuid();
        ProductId = productId;
        ProductName = productName.Trim();
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}
