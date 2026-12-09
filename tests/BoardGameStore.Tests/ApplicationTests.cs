using BoardGameStore.Application.Carts.UseCases;
using BoardGameStore.Application.Catalog.Models;
using BoardGameStore.Application.Catalog.UseCases;
using BoardGameStore.Application.Common;
using BoardGameStore.Application.Orders.Models;
using BoardGameStore.Application.Orders.UseCases;
using BoardGameStore.Domain.Carts;
using BoardGameStore.Domain.Catalog;
using BoardGameStore.Domain.ValueObjects;

namespace BoardGameStore.Tests;

[TestClass]
public sealed class ApplicationTests
{
    [TestMethod]
    public async Task GetActiveProductsAndCategoriesReturnsSuccess()
    {
        var category = new Category("Strategy");
        var categoryRepo = new TestCategoryRepository();
        categoryRepo.Categories[category.Id] = category;

        var productRepo = new TestProductRepository();
        var active = new Product("Active", new Price(25m), category.Id, 10);
        var inactive = new Product("Inactive", new Price(30m), category.Id, 10);
        inactive.Deactivate();
        productRepo.Products[active.Id] = active;
        productRepo.Products[inactive.Id] = inactive;

        var products = await new GetActiveProducts(productRepo).ExecuteAsync();
        var categories = await new GetCategories(categoryRepo).ExecuteAsync();

        Assert.IsTrue(products.IsSuccess);
        Assert.AreEqual(1, products.Value!.Count);
        Assert.IsTrue(categories.IsSuccess);
        Assert.AreEqual(category.Id, categories.Value!.Single().Id);
    }

    [TestMethod]
    public async Task CreateAndUpdateProductWorkWithRepositories()
    {
        var categoryRepo = new TestCategoryRepository();
        var productRepo = new TestProductRepository();
        var uow = new TestUnitOfWork();
        var category = new Category("Strategy");
        categoryRepo.Categories[category.Id] = category;

        var create = new CreateProduct(productRepo, categoryRepo, uow);
        var created = await create.ExecuteAsync(new CreateProductRequest("  Catan  ", null, 39.995m, category.Id, 7));
        Assert.IsTrue(created.IsSuccess);
        Assert.AreEqual(40.00m, created.Value!.Price);

        var update = new UpdateProduct(productRepo, categoryRepo, uow);
        var updated = await update.ExecuteAsync(created.Value.Id,
            new UpdateProductRequest("Catan New Edition", "Updated", 42.25m, category.Id));
        Assert.IsTrue(updated.IsSuccess);
        Assert.AreEqual("Catan New Edition", updated.Value!.Name);
        Assert.AreEqual(2, uow.SaveCount);
    }

    [TestMethod]
    public async Task CreateProductReturnsCategoryNotFound()
    {
        var result = await new CreateProduct(new TestProductRepository(), new TestCategoryRepository(), new TestUnitOfWork())
            .ExecuteAsync(new CreateProductRequest("Game", null, 10m, Guid.NewGuid(), 1));

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ApplicationErrorCode.CategoryNotFound, result.ErrorCode);
    }

    [TestMethod]
    public async Task AddAndSetCartItemSucceed()
    {
        var cartRepo = new TestCartRepository();
        var productRepo = new TestProductRepository();
        var uow = new TestUnitOfWork();
        var cart = new Cart(DateTimeOffset.UtcNow);
        var product = new Product("Game", new Price(10m), Guid.NewGuid(), 10);
        cartRepo.Carts[cart.Id] = cart;
        productRepo.Products[product.Id] = product;

        var add = await new AddCartItem(cartRepo, productRepo, uow).ExecuteAsync(cart.Id, product.Id, 2);
        Assert.IsTrue(add.IsSuccess);
        Assert.AreEqual(2, add.Value!.Items.Single().Quantity);

        var set = await new SetCartItemQuantity(cartRepo, productRepo, uow).ExecuteAsync(cart.Id, product.Id, 5);
        Assert.IsTrue(set.IsSuccess);
        Assert.AreEqual(5, set.Value!.Items.Single().Quantity);
    }

    [TestMethod]
    public async Task CheckoutSucceedsAndReservesStock()
    {
        var cartRepo = new TestCartRepository();
        var productRepo = new TestProductRepository();
        var customerRepo = new TestCustomerRepository();
        var orderRepo = new TestOrderRepository();
        var uow = new TestUnitOfWork();

        var cart = new Cart(DateTimeOffset.UtcNow);
        var product = new Product("Game", new Price(12.50m), Guid.NewGuid(), 5);
        cart.AddItem(product.Id, 2, DateTimeOffset.UtcNow);
        cartRepo.Carts[cart.Id] = cart;
        productRepo.Products[product.Id] = product;

        var result = await new CheckoutCart(cartRepo, productRepo, customerRepo, orderRepo, uow)
            .ExecuteAsync(new CheckoutRequest(cart.Id, "Ada", "Lovelace", "ada@example.com"));

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(3, product.StockQuantity);
        Assert.AreEqual(25m, result.Value!.TotalAmount);
        Assert.AreEqual(0, cart.Items.Count);
        Assert.AreEqual(1, orderRepo.Orders.Count);
    }

    [TestMethod]
    public async Task CheckoutFailsForInsufficientStockWithoutChangingState()
    {
        var cartRepo = new TestCartRepository();
        var productRepo = new TestProductRepository();
        var cart = new Cart(DateTimeOffset.UtcNow);
        var product = new Product("Game", new Price(10m), Guid.NewGuid(), 1);
        cart.AddItem(product.Id, 2, DateTimeOffset.UtcNow);
        cartRepo.Carts[cart.Id] = cart;
        productRepo.Products[product.Id] = product;

        var result = await new CheckoutCart(cartRepo, productRepo, new TestCustomerRepository(), new TestOrderRepository(), new TestUnitOfWork())
            .ExecuteAsync(new CheckoutRequest(cart.Id, "Ada", "Lovelace", "ada@example.com"));

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ApplicationErrorCode.InsufficientStock, result.ErrorCode);
        Assert.AreEqual(1, product.StockQuantity);
        Assert.AreEqual(1, cart.Items.Count);
    }

    [TestMethod]
    public async Task CheckoutRejectsEmptyCart()
    {
        var cartRepo = new TestCartRepository();
        var cart = new Cart(DateTimeOffset.UtcNow);
        cartRepo.Carts[cart.Id] = cart;

        var result = await new CheckoutCart(cartRepo, new TestProductRepository(), new TestCustomerRepository(), new TestOrderRepository(), new TestUnitOfWork())
            .ExecuteAsync(new CheckoutRequest(cart.Id, "Ada", "Lovelace", "ada@example.com"));

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ApplicationErrorCode.CartEmpty, result.ErrorCode);
    }

    [TestMethod]
    public async Task CancelOrderReturnsReservedStock()
    {
        var productRepo = new TestProductRepository();
        var orderRepo = new TestOrderRepository();
        var uow = new TestUnitOfWork();
        var product = new Product("Game", new Price(10m), Guid.NewGuid(), 8);
        product.ReserveStock(3);
        productRepo.Products[product.Id] = product;

        var details = new BoardGameStore.Domain.Customers.CustomerDetails("Ada", "Lovelace", "ada@example.com");
        var order = new BoardGameStore.Domain.Orders.Order(Guid.NewGuid(), details,
            [new BoardGameStore.Domain.Orders.OrderItem(product.Id, product.Name, product.Price, 3)], DateTimeOffset.UtcNow);
        orderRepo.Orders[order.Id] = order;

        var result = await new CancelOrder(orderRepo, productRepo, uow).ExecuteAsync(order.Id);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(BoardGameStore.Domain.Orders.OrderStatus.Cancelled, order.Status);
        Assert.AreEqual(8, product.StockQuantity);
    }

    [TestMethod]
    public void ApplicationResultFailureAndSuccessHaveStableShapes()
    {
        var success = ApplicationResult<string>.Success("ok");
        Assert.IsTrue(success.IsSuccess);
        Assert.AreEqual("ok", success.Value);
        Assert.IsNull(success.ErrorCode);

        var failure = ApplicationResult<string>.Failure(ApplicationErrorCode.InvalidInput, "bad");
        Assert.IsFalse(failure.IsSuccess);
        Assert.IsNull(failure.Value);
        Assert.AreEqual(ApplicationErrorCode.InvalidInput, failure.ErrorCode);
        Assert.AreEqual("bad", failure.ErrorMessage);
    }
}
