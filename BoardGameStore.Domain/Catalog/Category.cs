namespace BoardGameStore.Domain.Catalog;

public sealed class Category
{
    public Guid Id { get; }
    public string Name { get; private set; }
    public string? Description { get; private set; }

    public Category(string name, string? description = null)
    {
        Id = Guid.NewGuid();
        Name = NormalizeRequired(name, nameof(name));
        Description = NormalizeOptional(description);
    }

    public void Rename(string name)
    {
        Name = NormalizeRequired(name, nameof(name));
    }

    public void UpdateDescription(string? description)
    {
        Description = NormalizeOptional(description);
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
}
