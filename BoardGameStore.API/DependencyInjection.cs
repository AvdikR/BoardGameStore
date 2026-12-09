using BoardGameStore.Application.Carts.UseCases;
using BoardGameStore.Application.Catalog.UseCases;
using BoardGameStore.Application.Orders.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace BoardGameStore.API;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<GetActiveProducts>();
        services.AddScoped<GetProductById>();
        services.AddScoped<CreateProduct>();
        services.AddScoped<UpdateProduct>();
        services.AddScoped<ActivateProduct>();
        services.AddScoped<DeactivateProduct>();
        services.AddScoped<GetCategories>();
        services.AddScoped<CreateCategory>();
        services.AddScoped<UpdateCategory>();

        services.AddScoped<CreateCart>();
        services.AddScoped<GetCart>();
        services.AddScoped<AddCartItem>();
        services.AddScoped<SetCartItemQuantity>();
        services.AddScoped<RemoveCartItem>();

        services.AddScoped<CheckoutCart>();
        services.AddScoped<GetOrderById>();
        services.AddScoped<ConfirmOrder>();
        services.AddScoped<CancelOrder>();

        return services;
    }
}
