namespace BoardGameStore.Domain.Customers;

public sealed class Customer
{
    public Guid Id { get; }
    public CustomerDetails Details { get; private set; }
    public string FirstName => Details.FirstName;
    public string LastName => Details.LastName;
    public string Email => Details.Email;
    public string? Phone => Details.Phone;

    private Customer()
    {
        Details = null!;
    }

    public Customer(CustomerDetails details)
    {
        Id = Guid.NewGuid();
        Details = details ?? throw new ArgumentNullException(nameof(details));
    }

    public void UpdateDetails(CustomerDetails details)
    {
        Details = details ?? throw new ArgumentNullException(nameof(details));
    }
}
