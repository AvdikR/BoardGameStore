using BoardGameStore.Domain.Customers;

namespace BoardGameStore.Application.Orders.Abstractions;

public interface ICustomerRepository
{
    Task AddAsync(Customer customer, CancellationToken cancellationToken = default);
}
