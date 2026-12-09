using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Application.Catalog.Models;
using BoardGameStore.Application.Common;
using BoardGameStore.Domain.Catalog;
using BoardGameStore.Domain.ValueObjects;

namespace BoardGameStore.Application.Catalog.UseCases;

public sealed class UpdateProduct(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<ApplicationResult<ProductResponse>> ExecuteAsync(
        Guid id,
        UpdateProductRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty || request is null)
        {
            return ApplicationResult<ProductResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                "A valid product identifier and product data are required.");
        }

        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return ApplicationResult<ProductResponse>.Failure(
                ApplicationErrorCode.ProductNotFound,
                $"Product '{id}' was not found.");
        }

        if (request.CategoryId == Guid.Empty)
        {
            return ApplicationResult<ProductResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                "Category identifier cannot be empty.");
        }

        var category = await categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
        if (category is null)
        {
            return ApplicationResult<ProductResponse>.Failure(
                ApplicationErrorCode.CategoryNotFound,
                $"Category '{request.CategoryId}' was not found.");
        }

        try
        {
            var price = new Price(request.Price);
            product.Rename(request.Name);
            product.UpdateDescription(request.Description);
            product.ChangePrice(price);
            product.ChangeCategory(category.Id);
        }
        catch (ArgumentException exception)
        {
            return ApplicationResult<ProductResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                exception.Message);
        }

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
