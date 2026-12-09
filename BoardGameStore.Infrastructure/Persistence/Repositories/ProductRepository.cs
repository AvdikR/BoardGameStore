using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Domain.Catalog;
using BoardGameStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BoardGameStore.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository(BoardGameStoreDbContext dbContext) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetActiveAsync(
        Guid? categoryId,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Products.Where(product => product.IsActive);
        if (categoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == categoryId.Value);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return dbContext.Products.SingleOrDefaultAsync(product => product.Id == id, cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await dbContext.Products.AddAsync(product, cancellationToken);
    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (dbContext.Entry(product).State == EntityState.Detached)
        {
            dbContext.Products.Update(product);
        }

        return Task.CompletedTask;
    }
}
