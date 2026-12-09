using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Application.Catalog.Models;
using BoardGameStore.Application.Common;
using BoardGameStore.Domain.Catalog;

namespace BoardGameStore.Application.Catalog.UseCases;

public sealed class GetActiveProducts(IProductRepository productRepository)
{
    public async Task<ApplicationResult<IReadOnlyList<ProductResponse>>> ExecuteAsync(
        Guid? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        if (categoryId == Guid.Empty)
        {
            return ApplicationResult<IReadOnlyList<ProductResponse>>.Failure(
                ApplicationErrorCode.InvalidInput,
                "Category identifier cannot be empty.");
        }

        var products = await productRepository.GetActiveAsync(categoryId, cancellationToken);
        var response = products.Select(ToResponse).ToArray();
        return ApplicationResult<IReadOnlyList<ProductResponse>>.Success(response);
    }

    private static ProductResponse ToResponse(Product product)
    {
        return new ProductResponse(
            product.Id,
            product.Name,
            product.Description,
            product.Price.Amount,
            product.StockQuantity,
            product.CategoryId,
            product.IsActive);
    }
}
