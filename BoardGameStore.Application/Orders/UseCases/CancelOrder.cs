using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Application.Common;
using BoardGameStore.Application.Orders.Abstractions;
using BoardGameStore.Application.Orders.Models;
using BoardGameStore.Domain.Catalog;
using BoardGameStore.Domain.Orders;

namespace BoardGameStore.Application.Orders.UseCases;

public sealed class CancelOrder(
    IOrderRepository orderRepository,
    IProductRepository productRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<ApplicationResult<OrderResponse>> ExecuteAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        if (orderId == Guid.Empty)
        {
            return ApplicationResult<OrderResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                "Order identifier cannot be empty.");
        }

        var order = await orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
        {
            return ApplicationResult<OrderResponse>.Failure(
                ApplicationErrorCode.OrderNotFound,
                $"Order '{orderId}' was not found.");
        }

        if (order.Status != OrderStatus.Pending)
        {
            return ApplicationResult<OrderResponse>.Failure(
                ApplicationErrorCode.InvalidOrderTransition,
                $"An order in status {order.Status} cannot be cancelled.");
        }

        var productsToRelease = new List<(OrderItem Item, Product Product)>(order.Items.Count);
        foreach (var item in order.Items)
        {
            var product = await productRepository.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null)
            {
                return ApplicationResult<OrderResponse>.Failure(
                    ApplicationErrorCode.ProductNotFound,
                    $"Product '{item.ProductId}' was not found.");
            }

            try
            {
                _ = checked(product.StockQuantity + item.Quantity);
            }
            catch (OverflowException)
            {
                return ApplicationResult<OrderResponse>.Failure(
                    ApplicationErrorCode.StockOverflow,
                    $"Returning the reserved quantity for product '{product.Id}' exceeds the supported stock range.");
            }

            productsToRelease.Add((item, product));
        }

        order.Cancel();
        foreach (var entry in productsToRelease)
        {
            entry.Product.ReleaseReservedStock(entry.Item.Quantity);
        }

        await orderRepository.UpdateAsync(order, cancellationToken);
        foreach (var entry in productsToRelease)
        {
            await productRepository.UpdateAsync(entry.Product, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ApplicationResult<OrderResponse>.Success(OrderResponseMapper.Map(order));
    }
}
