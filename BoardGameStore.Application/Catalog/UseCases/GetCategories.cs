using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Application.Catalog.Models;
using BoardGameStore.Application.Common;
using BoardGameStore.Domain.Catalog;

namespace BoardGameStore.Application.Catalog.UseCases;

public sealed class GetCategories(ICategoryRepository categoryRepository)
{
    public async Task<ApplicationResult<IReadOnlyList<CategoryResponse>>> ExecuteAsync(
        CancellationToken cancellationToken = default)
    {
        var categories = await categoryRepository.GetAllAsync(cancellationToken);
        var response = categories.Select(ToResponse).ToArray();
        return ApplicationResult<IReadOnlyList<CategoryResponse>>.Success(response);
    }

    private static CategoryResponse ToResponse(Category category)
    {
        return new CategoryResponse(category.Id, category.Name, category.Description);
    }
}
