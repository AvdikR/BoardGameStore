using BoardGameStore.Application.Orders.Abstractions;
using BoardGameStore.Domain.Orders;
using BoardGameStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BoardGameStore.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository(BoardGameStoreDbContext dbContext) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return dbContext.Orders
            .Include(order => order.Items)
            .SingleOrDefaultAsync(order => order.Id == id, cancellationToken);
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await dbContext.Orders.AddAsync(order, cancellationToken);
    }

    public Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        if (dbContext.Entry(order).State == EntityState.Detached)
        {
            dbContext.Orders.Update(order);
        }

        return Task.CompletedTask;
    }
}
