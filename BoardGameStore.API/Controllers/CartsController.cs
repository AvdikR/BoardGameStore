using BoardGameStore.API.Common;
using BoardGameStore.API.Models;
using BoardGameStore.Application.Carts.Models;
using BoardGameStore.Application.Carts.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace BoardGameStore.API.Controllers;

[ApiController]
[Route("api/carts")]
public sealed class CartsController(
    CreateCart createCart,
    GetCart getCart,
    AddCartItem addCartItem,
    SetCartItemQuantity setCartItemQuantity,
    RemoveCartItem removeCartItem) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CartResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var result = await createCart.ExecuteAsync(cancellationToken);
        return ApplicationResultHttpMapper.Map(
            result,
            cart => CreatedAtAction(nameof(GetById), new { cartId = cart.Id }, cart));
    }

    [HttpGet("{cartId:guid}")]
    [ProducesResponseType(typeof(CartResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid cartId, CancellationToken cancellationToken)
    {
        var result = await getCart.ExecuteAsync(cartId, cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }

    [HttpPost("{cartId:guid}/items")]
    [ProducesResponseType(typeof(CartResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddItem(
        Guid cartId,
        [FromBody] AddCartItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await addCartItem.ExecuteAsync(cartId, request.ProductId, request.Quantity, cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }

    [HttpPatch("{cartId:guid}/items/{productId:guid}")]
    [ProducesResponseType(typeof(CartResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SetItemQuantity(
        Guid cartId,
        Guid productId,
        [FromBody] SetCartItemQuantityRequest request,
        CancellationToken cancellationToken)
    {
        var result = await setCartItemQuantity.ExecuteAsync(cartId, productId, request.Quantity, cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }

    [HttpDelete("{cartId:guid}/items/{productId:guid}")]
    [ProducesResponseType(typeof(CartResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveItem(
        Guid cartId,
        Guid productId,
        CancellationToken cancellationToken)
    {
        var result = await removeCartItem.ExecuteAsync(cartId, productId, cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }
}
