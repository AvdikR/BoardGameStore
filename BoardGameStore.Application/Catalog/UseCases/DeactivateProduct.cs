using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Application.Catalog.Models;
using BoardGameStore.Application.Common;
using BoardGameStore.Domain.Catalog;

namespace BoardGameStore.Application.Catalog.UseCases;

public sealed class DeactivateProduct(IProductRepository productRepository, IUnitOfWork unitOfWork)
{
    public async Task<ApplicationResult<ProductResponse>> ExecuteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
        {
            return ApplicationResult<ProductResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                "Product identifier cannot be empty.");
        }

        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return ApplicationResult<ProductResponse>.Failure(
                ApplicationErrorCode.ProductNotFound,
                $"Product '{id}' was not found.");
        }

        product.Deactivate();
        await productRepository.UpdateAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ApplicationResult<ProductResponse>.Success(ToResponse(product));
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
