using BoardGameStore.Domain.Catalog;

namespace BoardGameStore.Application.Catalog.Abstractions;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetActiveAsync(Guid? categoryId, CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
}
