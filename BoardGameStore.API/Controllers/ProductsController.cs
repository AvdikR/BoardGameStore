using BoardGameStore.Application.Catalog.Models;
using BoardGameStore.Application.Catalog.UseCases;
using BoardGameStore.API.Common;
using Microsoft.AspNetCore.Mvc;

namespace BoardGameStore.API.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(
    GetActiveProducts getActiveProducts,
    GetProductById getProductById,
    CreateProduct createProduct,
    UpdateProduct updateProduct,
    ActivateProduct activateProduct,
    DeactivateProduct deactivateProduct) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetActive(
        [FromQuery] Guid? categoryId,
        CancellationToken cancellationToken)
    {
        var result = await getActiveProducts.ExecuteAsync(categoryId, cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await getProductById.ExecuteAsync(id, cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await createProduct.ExecuteAsync(request, cancellationToken);
        return ApplicationResultHttpMapper.Map(
            result,
            product => CreatedAtAction(nameof(GetById), new { id = product.Id }, product));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateProductRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await updateProduct.ExecuteAsync(id, request, cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }

    [HttpPatch("{id:guid}/activate")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
    {
        var result = await activateProduct.ExecuteAsync(id, cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }

    [HttpPatch("{id:guid}/deactivate")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var result = await deactivateProduct.ExecuteAsync(id, cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }
}
