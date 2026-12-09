using BoardGameStore.Domain.Catalog;
using BoardGameStore.Domain.ValueObjects;
using BoardGameStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BoardGameStore.Tests;

[TestClass]
public sealed class InfrastructureTests
{
    [TestMethod]
    public async Task DbContextCanPersistAndReadCatalogInMemory()
    {
        var databaseName = $"BoardGameStore.Tests.{Guid.NewGuid()}";
        var options = new DbContextOptionsBuilder<BoardGameStoreDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        await using (var db = new BoardGameStoreDbContext(options))
        {
            var category = new Category("Strategy");
            var product = new Product("Catan", new Price(39.99m), category.Id, 12);
            db.Categories.Add(category);
            db.Products.Add(product);
            await db.SaveChangesAsync();
        }

        await using (var db = new BoardGameStoreDbContext(options))
        {
            Assert.AreEqual(1, await db.Categories.CountAsync());
            Assert.AreEqual(1, await db.Products.CountAsync());
        }
    }
}
