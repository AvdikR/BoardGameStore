using BoardGameStore.Domain.ValueObjects;

namespace BoardGameStore.Domain.Catalog;

public sealed class Product
{
    public Guid Id { get; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public Price Price { get; private set; }
    public int StockQuantity { get; private set; }
    public Guid CategoryId { get; private set; }
    public bool IsActive { get; private set; }

    private Product()
    {
        Name = null!;
        Price = null!;
    }

    public Product(
        string name,
        Price price,
        Guid categoryId,
        int stockQuantity = 0,
        string? description = null)
    {
        Id = Guid.NewGuid();
        Name = NormalizeRequired(name, nameof(name));
        Price = price ?? throw new ArgumentNullException(nameof(price));
        CategoryId = RequireIdentifier(categoryId, nameof(categoryId));
        Description = NormalizeOptional(description);

        if (stockQuantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stockQuantity), "Stock quantity cannot be negative.");
        }

        StockQuantity = stockQuantity;
        IsActive = true;
    }

    public void Rename(string name)
    {
        Name = NormalizeRequired(name, nameof(name));
    }

    public void UpdateDescription(string? description)
    {
        Description = NormalizeOptional(description);
    }

    public void ChangePrice(Price price)
    {
        Price = price ?? throw new ArgumentNullException(nameof(price));
    }

    public void ChangeCategory(Guid categoryId)
    {
        CategoryId = RequireIdentifier(categoryId, nameof(categoryId));
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void ReserveStock(int quantity)
    {
        RequirePositiveQuantity(quantity);

        if (!IsActive)
        {
            throw new InvalidOperationException("Inactive products cannot be reserved.");
        }

        if (quantity > StockQuantity)
        {
            throw new InvalidOperationException("There is not enough stock to reserve this quantity.");
        }

        StockQuantity -= quantity;
    }

    public void ReleaseReservedStock(int quantity)
    {
        RequirePositiveQuantity(quantity);
        StockQuantity = checked(StockQuantity + quantity);
    }

    private static string NormalizeRequired(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value.Trim();
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static Guid RequireIdentifier(Guid value, string parameterName)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Identifier cannot be empty.", parameterName);
        }

        return value;
    }

    private static void RequirePositiveQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }
    }
}
