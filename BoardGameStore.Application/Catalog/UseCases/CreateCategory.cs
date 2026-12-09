using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Application.Catalog.Models;
using BoardGameStore.Application.Common;
using BoardGameStore.Domain.Catalog;

namespace BoardGameStore.Application.Catalog.UseCases;

public sealed class CreateCategory(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
{
    public async Task<ApplicationResult<CategoryResponse>> ExecuteAsync(
        CreateCategoryRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            return ApplicationResult<CategoryResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                "Category data is required.");
        }

        Category category;
        try
        {
            category = new Category(request.Name, request.Description);
        }
        catch (ArgumentException exception)
        {
            return ApplicationResult<CategoryResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                exception.Message);
        }

        await categoryRepository.AddAsync(category, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ApplicationResult<CategoryResponse>.Success(ToResponse(category));
    }

    private static CategoryResponse ToResponse(Category category)
    {
        return new CategoryResponse(category.Id, category.Name, category.Description);
    }
}
