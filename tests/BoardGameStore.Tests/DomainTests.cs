using BoardGameStore.Domain.Carts;
using BoardGameStore.Domain.Catalog;
using BoardGameStore.Domain.Customers;
using BoardGameStore.Domain.Orders;
using BoardGameStore.Domain.ValueObjects;

namespace BoardGameStore.Tests;

[TestClass]
public sealed class DomainTests
{
    [TestMethod]
    public void PriceRejectsNegativeAndRoundsAwayFromZero()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Price(-0.01m));
        Assert.AreEqual(10.13m, new Price(10.125m).Amount);
    }

    [TestMethod]
    public void ProductRequiresPositiveStockAndEnforcesActiveReservation()
    {
        var categoryId = Guid.NewGuid();
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Product("Game", new Price(10m), categoryId, -1));

        var product = new Product("Game", new Price(10m), categoryId, 5);
        product.ReserveStock(3);
        Assert.AreEqual(2, product.StockQuantity);
        product.ReleaseReservedStock(3);
        Assert.AreEqual(5, product.StockQuantity);

        product.Deactivate();
        Assert.ThrowsExactly<InvalidOperationException>(() => product.ReserveStock(1));
    }

    [TestMethod]
    public void CartSupportsAddSetAndRemove()
    {
        var created = DateTimeOffset.UtcNow;
        var cart = new Cart(created);
        var productId = Guid.NewGuid();

        cart.AddItem(productId, 2, created.AddSeconds(1));
        Assert.AreEqual(2, cart.Items.Single().Quantity);
        cart.SetItemQuantity(productId, 4, created.AddSeconds(2));
        Assert.AreEqual(4, cart.Items.Single().Quantity);
        cart.RemoveItem(productId, created.AddSeconds(3));
        Assert.AreEqual(0, cart.Items.Count);
    }

    [TestMethod]
    public void CartRejectsNonPositiveQuantityAndMissingRemoval()
    {
        var now = DateTimeOffset.UtcNow;
        var cart = new Cart(now);
        var productId = Guid.NewGuid();

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => cart.AddItem(productId, 0, now));
        Assert.ThrowsExactly<KeyNotFoundException>(() => cart.RemoveItem(productId, now));
    }

    [TestMethod]
    public void OrderStatusAllowsOnlyPendingTransitions()
    {
        var details = new CustomerDetails("Ada", "Lovelace", "ada@example.com");
        var item = new OrderItem(Guid.NewGuid(), "Game", new Price(12.50m), 2);
        var order = new Order(Guid.NewGuid(), details, [item], DateTimeOffset.UtcNow);

        order.Confirm();
        Assert.AreEqual(OrderStatus.Confirmed, order.Status);
        Assert.ThrowsExactly<InvalidOperationException>(order.Cancel);

        var cancellable = new Order(Guid.NewGuid(), details, [item], DateTimeOffset.UtcNow);
        cancellable.Cancel();
        Assert.AreEqual(OrderStatus.Cancelled, cancellable.Status);
    }

    [TestMethod]
    public void OrderCalculatesLineAndTotalAmounts()
    {
        var details = new CustomerDetails("Ada", "Lovelace", "ada@example.com");
        var first = new OrderItem(Guid.NewGuid(), "Game", new Price(12.50m), 2);
        var second = new OrderItem(Guid.NewGuid(), "Expansion", new Price(5.555m), 3);
        var order = new Order(Guid.NewGuid(), details, [first, second], DateTimeOffset.UtcNow);

        Assert.AreEqual(25.00m, first.LineTotal.Amount);
        Assert.AreEqual(16.68m, second.LineTotal.Amount);
        Assert.AreEqual(41.68m, order.TotalAmount.Amount);
    }

    [TestMethod]
    public void OrderRejectsEmptyAndDuplicateItems()
    {
        var details = new CustomerDetails("Ada", "Lovelace", "ada@example.com");
        Assert.ThrowsExactly<ArgumentException>(() => new Order(Guid.NewGuid(), details, [], DateTimeOffset.UtcNow));

        var productId = Guid.NewGuid();
        var item = new OrderItem(productId, "Game", new Price(10m), 1);
        Assert.ThrowsExactly<ArgumentException>(() => new Order(Guid.NewGuid(), details, [item, item], DateTimeOffset.UtcNow));
    }
}
