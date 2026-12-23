using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using OrderService.DataAccess.Postgres;
using OrderService.DataAccess.Postgres.Entities;
using OrderService.WebApi.UseCases.CreateOrder;
using OrderService.WebApi.UseCases.DeleteOrder;
using OrderService.WebApi.UseCases.GetOrder;

namespace OrderService.Tests;

public class OrderTests
{
    private OrderDbContext _dbContext = null!;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<OrderDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _dbContext = new OrderDbContext(options);
    }

    [TearDown]
    public void TearDown() => _dbContext.Dispose();

    [Test]
    public async Task GetOrder_ExistingId_ReturnsOrder()
    {
        var order = new Order { Id = Guid.NewGuid(), ProductName = "Мышь", Quantity = 2, TotalPrice = 3000m };
        _dbContext.Orders.Add(order);
        await _dbContext.SaveChangesAsync();

        var handler = new GetOrderHandler(_dbContext);
        var result = await handler.Handle(new GetOrderQuery(order.Id), CancellationToken.None);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.ProductName, Is.EqualTo("Мышь"));
    }

    [Test]
    public async Task DeleteOrder_ExistingId_RemovesFromDatabase()
    {
        var order = new Order { Id = Guid.NewGuid(), ProductName = "Кабель", Quantity = 1, TotalPrice = 500m };
        _dbContext.Orders.Add(order);
        await _dbContext.SaveChangesAsync();

        var handler = new DeleteOrderHandler(_dbContext);
        var deleted = await handler.Handle(new DeleteOrderCommand(order.Id), CancellationToken.None);

        Assert.That(deleted, Is.True);
        Assert.That(await _dbContext.Orders.FindAsync(order.Id), Is.Null);
    }

    [Test]
    public void CreateOrderValidator_ZeroQuantity_FailsValidation()
    {
        var validator = new CreateOrderValidator();
        var result = validator.Validate(new CreateOrderCommand("Монитор", 0, 15000m));

        Assert.That(result.IsValid, Is.False);
    }
}
