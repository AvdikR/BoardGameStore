using BoardGameStore.Application.Common;

namespace BoardGameStore.Infrastructure.Persistence;

public sealed class UnitOfWork(BoardGameStoreDbContext dbContext) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
