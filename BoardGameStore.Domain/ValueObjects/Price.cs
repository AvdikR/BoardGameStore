namespace BoardGameStore.Domain.ValueObjects;

public sealed record Price
{
    public decimal Amount { get; }

    public Price(decimal amount)
    {
        if (amount < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Price cannot be negative.");
        }

        Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
    }

    public Price Add(Price other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new Price(checked(Amount + other.Amount));
    }

    public Price Multiply(int quantity)
    {
        if (quantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity cannot be negative.");
        }

        return new Price(checked(Amount * quantity));
    }
}
