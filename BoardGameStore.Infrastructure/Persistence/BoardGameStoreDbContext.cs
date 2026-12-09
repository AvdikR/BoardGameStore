using BoardGameStore.Domain.Carts;
using BoardGameStore.Domain.Catalog;
using BoardGameStore.Domain.Customers;
using BoardGameStore.Domain.Orders;
using BoardGameStore.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace BoardGameStore.Infrastructure.Persistence;

public sealed class BoardGameStoreDbContext(DbContextOptions<BoardGameStoreDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
        modelBuilder.ApplyConfiguration(new CartConfiguration());
        modelBuilder.ApplyConfiguration(new OrderConfiguration());
        modelBuilder.ApplyConfiguration(new OrderItemConfiguration());
    }
}
