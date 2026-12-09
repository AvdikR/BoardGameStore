using BoardGameStore.Application.Orders.Abstractions;
using BoardGameStore.Domain.Customers;
using BoardGameStore.Infrastructure.Persistence;

namespace BoardGameStore.Infrastructure.Persistence.Repositories;

public sealed class CustomerRepository(BoardGameStoreDbContext dbContext) : ICustomerRepository
{
    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        await dbContext.Customers.AddAsync(customer, cancellationToken);
    }
}
