using BoardGameStore.Domain.Customers;
using BoardGameStore.Domain.ValueObjects;

namespace BoardGameStore.Domain.Orders;

public sealed class Order
{
    private readonly List<OrderItem> _items;

    public Guid Id { get; }
    public Guid CustomerId { get; }
    public CustomerDetails CustomerDetails { get; }
    public DateTimeOffset CreatedAt { get; }
    public OrderStatus Status { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public Price TotalAmount => _items.Aggregate(new Price(0m), (total, item) => total.Add(item.LineTotal));

    private Order()
    {
        _items = [];
        CustomerDetails = null!;
    }

    public Order(
        Guid customerId,
        CustomerDetails customerDetails,
        IEnumerable<OrderItem> items,
        DateTimeOffset createdAt)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("Customer identifier cannot be empty.", nameof(customerId));
        }

        CustomerId = customerId;
        CustomerDetails = customerDetails ?? throw new ArgumentNullException(nameof(customerDetails));
        ArgumentNullException.ThrowIfNull(items);

        _items = items.ToList();
        if (_items.Count == 0)
        {
            throw new ArgumentException("An order must contain at least one item.", nameof(items));
        }

        if (_items.Any(item => item is null))
        {
            throw new ArgumentException("Order items cannot contain null values.", nameof(items));
        }

        if (_items.Select(item => item.ProductId).Distinct().Count() != _items.Count)
        {
            throw new ArgumentException("An order cannot contain duplicate product items.", nameof(items));
        }

        Id = Guid.NewGuid();
        CreatedAt = createdAt;
        Status = OrderStatus.Pending;
    }

    public void Confirm()
    {
        EnsurePending();
        Status = OrderStatus.Confirmed;
    }

    public void Cancel()
    {
        EnsurePending();
        Status = OrderStatus.Cancelled;
    }

    private void EnsurePending()
    {
        if (Status != OrderStatus.Pending)
        {
            throw new InvalidOperationException($"An order in status {Status} cannot be changed.");
        }
    }
}
