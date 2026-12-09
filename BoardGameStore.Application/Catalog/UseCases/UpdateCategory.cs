using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Application.Catalog.Models;
using BoardGameStore.Application.Common;
using BoardGameStore.Domain.Catalog;

namespace BoardGameStore.Application.Catalog.UseCases;

public sealed class UpdateCategory(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
{
    public async Task<ApplicationResult<CategoryResponse>> ExecuteAsync(
        Guid id,
        UpdateCategoryRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty || request is null)
        {
            return ApplicationResult<CategoryResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                "A valid category identifier and category data are required.");
        }

        var category = await categoryRepository.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return ApplicationResult<CategoryResponse>.Failure(
                ApplicationErrorCode.CategoryNotFound,
                $"Category '{id}' was not found.");
        }

        try
        {
            category.Rename(request.Name);
            category.UpdateDescription(request.Description);
        }
        catch (ArgumentException exception)
        {
            return ApplicationResult<CategoryResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                exception.Message);
        }

        await categoryRepository.UpdateAsync(category, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ApplicationResult<CategoryResponse>.Success(ToResponse(category));
    }

    private static CategoryResponse ToResponse(Category category)
    {
        return new CategoryResponse(category.Id, category.Name, category.Description);
    }
}
