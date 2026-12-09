using BoardGameStore.Application.Carts.Abstractions;
using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Application.Common;
using BoardGameStore.Application.Orders.Abstractions;
using BoardGameStore.Domain.Carts;
using BoardGameStore.Domain.Catalog;
using BoardGameStore.Domain.Customers;
using BoardGameStore.Domain.Orders;

namespace BoardGameStore.Tests;

public sealed class TestProductRepository : IProductRepository
{
    public Dictionary<Guid, Product> Products { get; } = [];

    public Task<IReadOnlyList<Product>> GetActiveAsync(Guid? categoryId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Product> result = Products.Values
            .Where(product => product.IsActive)
            .Where(product => categoryId is null || product.CategoryId == categoryId)
            .ToArray();
        return Task.FromResult(result);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Products.GetValueOrDefault(id));

    public Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        Products[product.Id] = product;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        Products[product.Id] = product;
        return Task.CompletedTask;
    }
}

public sealed class TestCategoryRepository : ICategoryRepository
{
    public Dictionary<Guid, Category> Categories { get; } = [];

    public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Category>>(Categories.Values.ToArray());

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Categories.GetValueOrDefault(id));

    public Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        Categories[category.Id] = category;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Category category, CancellationToken cancellationToken = default)
    {
        Categories[category.Id] = category;
        return Task.CompletedTask;
    }
}

public sealed class TestCartRepository : ICartRepository
{
    public Dictionary<Guid, Cart> Carts { get; } = [];

    public Task<Cart?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Carts.GetValueOrDefault(id));

    public Task AddAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        Carts[cart.Id] = cart;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        Carts[cart.Id] = cart;
        return Task.CompletedTask;
    }
}

public sealed class TestOrderRepository : IOrderRepository
{
    public Dictionary<Guid, Order> Orders { get; } = [];

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Orders.GetValueOrDefault(id));

    public Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        Orders[order.Id] = order;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        Orders[order.Id] = order;
        return Task.CompletedTask;
    }
}

public sealed class TestCustomerRepository : ICustomerRepository
{
    public List<Customer> Customers { get; } = [];

    public Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        Customers.Add(customer);
        return Task.CompletedTask;
    }
}

public sealed class TestUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.CompletedTask;
    }
}
