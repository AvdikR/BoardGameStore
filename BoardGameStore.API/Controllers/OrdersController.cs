using BoardGameStore.API.Common;
using BoardGameStore.Application.Orders.Models;
using BoardGameStore.Application.Orders.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace BoardGameStore.API.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(
    CheckoutCart checkoutCart,
    GetOrderById getOrderById,
    ConfirmOrder confirmOrder,
    CancelOrder cancelOrder) : ControllerBase
{
    [HttpPost("checkout")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Checkout(
        [FromBody] CheckoutRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await checkoutCart.ExecuteAsync(request, cancellationToken);
        return ApplicationResultHttpMapper.Map(
            result,
            order => CreatedAtAction(nameof(GetById), new { orderId = order.Id }, order));
    }

    [HttpGet("{orderId:guid}")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid orderId, CancellationToken cancellationToken)
    {
        var result = await getOrderById.ExecuteAsync(orderId, cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }

    [HttpPost("{orderId:guid}/confirm")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Confirm(Guid orderId, CancellationToken cancellationToken)
    {
        var result = await confirmOrder.ExecuteAsync(orderId, cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }

    [HttpPost("{orderId:guid}/cancel")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(Guid orderId, CancellationToken cancellationToken)
    {
        var result = await cancelOrder.ExecuteAsync(orderId, cancellationToken);
        return ApplicationResultHttpMapper.Map(result);
    }
}
