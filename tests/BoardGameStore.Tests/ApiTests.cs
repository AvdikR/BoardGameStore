using System.Net;
using System.Net.Http.Json;
using BoardGameStore.API.Common;
using BoardGameStore.API.Controllers;
using BoardGameStore.Application.Carts.Abstractions;
using BoardGameStore.Application.Catalog.Abstractions;
using BoardGameStore.Application.Catalog.Models;
using BoardGameStore.Application.Common;
using BoardGameStore.Application.Orders.Abstractions;
using BoardGameStore.Domain.Carts;
using BoardGameStore.Domain.Catalog;
using BoardGameStore.Domain.ValueObjects;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BoardGameStore.Tests;

[TestClass]
public sealed class ApiTests
{
    [TestMethod]
    public void ResultMapperCreatesProblemDetailsForCommonFailures()
    {
        var result = ApplicationResult<string>.Failure(ApplicationErrorCode.CartEmpty, "Cart is empty.");
        var httpResult = ApplicationResultHttpMapper.Map(result);

        var objectResult = httpResult as Microsoft.AspNetCore.Mvc.ObjectResult;
        Assert.IsNotNull(objectResult);
        Assert.AreEqual((int)HttpStatusCode.Conflict, objectResult.StatusCode);
        var problem = objectResult.Value as Microsoft.AspNetCore.Mvc.ProblemDetails;
        Assert.IsNotNull(problem);
        Assert.AreEqual("Cart is empty.", problem.Detail);
    }

    [TestMethod]
    public async Task HttpCatalogAndCartOperationsAndOpenApiWork()
    {
        var products = new TestProductRepository();
        var categories = new TestCategoryRepository();
        var carts = new TestCartRepository();
        var uow = new TestUnitOfWork();

        var category = new Category("Strategy");
        var product = new Product("Catan", new Price(39.99m), category.Id, 8);
        categories.Categories[category.Id] = category;
        products.Products[product.Id] = product;

        await using var factory = new TestApplicationFactory(products, categories, carts, uow);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var getProducts = await client.GetAsync($"/api/products?categoryId={category.Id}");
        Assert.AreEqual(HttpStatusCode.OK, getProducts.StatusCode);

        var createCart = await client.PostAsync("/api/carts", content: null);
        Assert.AreEqual(HttpStatusCode.Created, createCart.StatusCode);
        var cart = await createCart.Content.ReadFromJsonAsync<BoardGameStore.Application.Carts.Models.CartResponse>();
        Assert.IsNotNull(cart);

        var addResponse = await client.PostAsJsonAsync($"/api/carts/{cart.Id}/items", new
        {
            ProductId = product.Id,
            Quantity = 2
        });
        Assert.AreEqual(HttpStatusCode.OK, addResponse.StatusCode);

        var missing = await client.GetAsync($"/api/products/{Guid.NewGuid()}");
        Assert.AreEqual(HttpStatusCode.NotFound, missing.StatusCode);

        var openApi = await client.GetAsync("/openapi/v1.json");
        Assert.AreEqual(HttpStatusCode.OK, openApi.StatusCode);
    }

    private sealed class TestApplicationFactory(
        TestProductRepository products,
        TestCategoryRepository categories,
        TestCartRepository carts,
        TestUnitOfWork uow) : WebApplicationFactory<ProductsController>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IProductRepository>();
                services.RemoveAll<ICategoryRepository>();
                services.RemoveAll<ICartRepository>();
                services.RemoveAll<IOrderRepository>();
                services.RemoveAll<BoardGameStore.Application.Orders.Abstractions.ICustomerRepository>();
                services.RemoveAll<BoardGameStore.Application.Common.IUnitOfWork>();

                services.AddSingleton<IProductRepository>(products);
                services.AddSingleton<ICategoryRepository>(categories);
                services.AddSingleton<ICartRepository>(carts);
                services.AddSingleton<IUnitOfWork>(uow);
                services.AddSingleton<IOrderRepository>(new TestOrderRepository());
                services.AddSingleton<BoardGameStore.Application.Orders.Abstractions.ICustomerRepository>(new TestCustomerRepository());
            });
        }
    }
}
