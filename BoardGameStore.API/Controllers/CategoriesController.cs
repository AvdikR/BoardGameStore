using BoardGameStore.Application.Catalog.Models;
using BoardGameStore.Application.Catalog.UseCases;
using BoardGameStore.API.Common;
using Microsoft.AspNetCore.Mvc;

namespace BoardGameStore.API.Controllers;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController(
    GetCategories getCategories,
    CreateCategory createCategory,
    UpdateCategory updateCategory) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await getCategories.ExecuteAsync(cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateCategoryRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await createCategory.ExecuteAsync(request, cancellationToken);
        return ApplicationResultHttpMapper.Map(
            result,
            category => new ObjectResult(category) { StatusCode = StatusCodes.Status201Created });
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateCategoryRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await updateCategory.ExecuteAsync(id, request, cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }
}
