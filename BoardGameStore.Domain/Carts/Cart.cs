namespace BoardGameStore.Domain.Carts;

public sealed class Cart
{
    private readonly List<CartItem> _items = [];

    public Guid Id { get; }
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

    public Cart(DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public void AddItem(Guid productId, int quantity, DateTimeOffset updatedAt)
    {
        ValidateUpdateTime(updatedAt);

        if (productId == Guid.Empty)
        {
            throw new ArgumentException("Product identifier cannot be empty.", nameof(productId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        var existingItem = _items.Find(item => item.ProductId == productId);
        if (existingItem is null)
        {
            _items.Add(new CartItem(productId, quantity));
        }
        else
        {
            existingItem.ChangeQuantity(checked(existingItem.Quantity + quantity));
        }

        UpdatedAt = updatedAt;
    }

    public void SetItemQuantity(Guid productId, int quantity, DateTimeOffset updatedAt)
    {
        ValidateUpdateTime(updatedAt);

        if (productId == Guid.Empty)
        {
            throw new ArgumentException("Product identifier cannot be empty.", nameof(productId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        var item = _items.Find(cartItem => cartItem.ProductId == productId)
            ?? throw new KeyNotFoundException("The product is not present in the cart.");

        item.ChangeQuantity(quantity);
        UpdatedAt = updatedAt;
    }

    public void RemoveItem(Guid productId, DateTimeOffset updatedAt)
    {
        ValidateUpdateTime(updatedAt);

        if (productId == Guid.Empty)
        {
            throw new ArgumentException("Product identifier cannot be empty.", nameof(productId));
        }

        var item = _items.Find(cartItem => cartItem.ProductId == productId)
            ?? throw new KeyNotFoundException("The product is not present in the cart.");

        _items.Remove(item);
        UpdatedAt = updatedAt;
    }

    private void ValidateUpdateTime(DateTimeOffset updatedAt)
    {
        if (updatedAt < UpdatedAt)
        {
            throw new ArgumentOutOfRangeException(nameof(updatedAt), "Cart update time cannot move backwards.");
        }
    }
}
