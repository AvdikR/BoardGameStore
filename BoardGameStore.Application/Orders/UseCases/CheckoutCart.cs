using BoardGameStore.Application.Carts.Abstractions;
using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Application.Common;
using BoardGameStore.Application.Orders.Abstractions;
using BoardGameStore.Application.Orders.Models;
using BoardGameStore.Domain.Catalog;
using BoardGameStore.Domain.Carts;
using BoardGameStore.Domain.Customers;
using BoardGameStore.Domain.Orders;
using BoardGameStore.Domain.ValueObjects;

namespace BoardGameStore.Application.Orders.UseCases;

public sealed class CheckoutCart(
    ICartRepository cartRepository,
    IProductRepository productRepository,
    ICustomerRepository customerRepository,
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<ApplicationResult<OrderResponse>> ExecuteAsync(
        CheckoutRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || request.CartId == Guid.Empty)
        {
            return ApplicationResult<OrderResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                "A valid cart and customer details are required.");
        }

        CustomerDetails customerDetails;
        try
        {
            customerDetails = new CustomerDetails(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Phone);
        }
        catch (ArgumentException exception)
        {
            return ApplicationResult<OrderResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                exception.Message);
        }

        var cart = await cartRepository.GetByIdAsync(request.CartId, cancellationToken);
        if (cart is null)
        {
            return ApplicationResult<OrderResponse>.Failure(
                ApplicationErrorCode.CartNotFound,
                $"Cart '{request.CartId}' was not found.");
        }

        var cartItems = cart.Items.ToArray();
        if (cartItems.Length == 0)
        {
            return ApplicationResult<OrderResponse>.Failure(
                ApplicationErrorCode.CartEmpty,
                "An empty cart cannot be checked out.");
        }

        var productsToReserve = new List<(CartItem CartItem, Product Product)>(cartItems.Length);
        foreach (var cartItem in cartItems)
        {
            var product = await productRepository.GetByIdAsync(cartItem.ProductId, cancellationToken);
            if (product is null)
            {
                return ApplicationResult<OrderResponse>.Failure(
                    ApplicationErrorCode.ProductNotFound,
                    $"Product '{cartItem.ProductId}' was not found.");
            }

            if (!product.IsActive)
            {
                return ApplicationResult<OrderResponse>.Failure(
                    ApplicationErrorCode.ProductInactive,
                    $"Product '{product.Id}' is inactive.");
            }

            if (product.StockQuantity < cartItem.Quantity)
            {
                return ApplicationResult<OrderResponse>.Failure(
                    ApplicationErrorCode.InsufficientStock,
                    $"Product '{product.Id}' does not have enough stock.");
            }

            productsToReserve.Add((cartItem, product));
        }

        Customer customer = new(customerDetails);
        Order order;
        try
        {
            var orderItems = productsToReserve
                .Select(entry => new OrderItem(
                    entry.Product.Id,
                    entry.Product.Name,
                    entry.Product.Price,
                    entry.CartItem.Quantity))
                .ToArray();

            order = new Order(customer.Id, customerDetails, orderItems, DateTimeOffset.UtcNow);
        }
        catch (ArgumentException exception)
        {
            return ApplicationResult<OrderResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                exception.Message);
        }
        catch (OverflowException)
        {
            return ApplicationResult<OrderResponse>.Failure(
                ApplicationErrorCode.InvalidInput,
                "The order total exceeds the supported monetary range.");
        }

        foreach (var entry in productsToReserve)
        {
            entry.Product.ReserveStock(entry.CartItem.Quantity);
        }

        await customerRepository.AddAsync(customer, cancellationToken);
        await orderRepository.AddAsync(order, cancellationToken);
        foreach (var entry in productsToReserve)
        {
            await productRepository.UpdateAsync(entry.Product, cancellationToken);
        }

        var updatedAt = DateTimeOffset.UtcNow;
        foreach (var cartItem in cartItems)
        {
            cart.RemoveItem(cartItem.ProductId, updatedAt);
        }

        await cartRepository.UpdateAsync(cart, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ApplicationResult<OrderResponse>.Success(OrderResponseMapper.Map(order));
    }
}
