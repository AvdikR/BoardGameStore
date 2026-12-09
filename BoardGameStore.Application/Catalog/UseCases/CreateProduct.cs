using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Application.Catalog.Models;
using BoardGameStore.Application.Common;
using BoardGameStore.Domain.Catalog;
using BoardGameStore.Domain.ValueObjects;

namespace BoardGameStore.Application.Catalog.UseCases;

public sealed class CreateProduct(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<ApplicationResult<ProductResponse>> ExecuteAsync(
        CreateProductRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            return ApplicationResult<ProductResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                "Product data is required.");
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

        Product product;
        try
        {
            product = new Product(
                request.Name,
                new Price(request.Price),
                category.Id,
                request.InitialStockQuantity,
                request.Description);
        }
        catch (ArgumentException exception)
        {
            return ApplicationResult<ProductResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                exception.Message);
        }

        await productRepository.AddAsync(product, cancellationToken);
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
