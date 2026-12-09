using BoardGameStore.Application.Carts.Abstractions;
using BoardGameStore.Domain.Carts;
using BoardGameStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BoardGameStore.Infrastructure.Persistence.Repositories;

public sealed class CartRepository(BoardGameStoreDbContext dbContext) : ICartRepository
{
    public Task<Cart?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return dbContext.Carts
            .Include(cart => cart.Items)
            .SingleOrDefaultAsync(cart => cart.Id == id, cancellationToken);
    }

    public async Task AddAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        await dbContext.Carts.AddAsync(cart, cancellationToken);
    }

    public Task UpdateAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        if (dbContext.Entry(cart).State == EntityState.Detached)
        {
            dbContext.Carts.Update(cart);
        }

        return Task.CompletedTask;
    }
}
