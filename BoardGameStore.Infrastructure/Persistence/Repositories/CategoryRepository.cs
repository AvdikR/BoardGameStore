using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Domain.Catalog;
using BoardGameStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BoardGameStore.Infrastructure.Persistence.Repositories;

public sealed class CategoryRepository(BoardGameStoreDbContext dbContext) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Categories.ToListAsync(cancellationToken);
    }

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return dbContext.Categories.SingleOrDefaultAsync(category => category.Id == id, cancellationToken);
    }

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        await dbContext.Categories.AddAsync(category, cancellationToken);
    }

    public Task UpdateAsync(Category category, CancellationToken cancellationToken = default)
    {
        if (dbContext.Entry(category).State == EntityState.Detached)
        {
            dbContext.Categories.Update(category);
        }

        return Task.CompletedTask;
    }
}
