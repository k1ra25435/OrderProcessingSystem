using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using PaymentService.DataAccess.Postgres;
using PaymentService.DataAccess.Postgres.Entities;
using PaymentService.WebApi.UseCases.CreatePayment;
using PaymentService.WebApi.UseCases.GetPayment;

namespace PaymentService.Tests;

public class PaymentTests
{
    private PaymentDbContext _dbContext = null!;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<PaymentDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _dbContext = new PaymentDbContext(options);
    }

    [TearDown]
    public void TearDown() => _dbContext.Dispose();

    [Test]
    public async Task CreatePayment_ValidData_SavesToDatabase()
    {
        var handler = new CreatePaymentHandler(_dbContext);
        var command = new CreatePaymentCommand(Guid.NewGuid(), 2500m);

        var paymentId = await handler.Handle(command, CancellationToken.None);
        var saved = await _dbContext.Payments.FindAsync(paymentId);

        Assert.That(saved, Is.Not.Null);
        Assert.That(saved!.Amount, Is.EqualTo(2500m));
        Assert.That(saved.Status, Is.EqualTo(PaymentStatus.Pending));
    }

    [Test]
    public async Task GetPayment_ExistingId_ReturnsPayment()
    {
        var payment = new Payment { Id = Guid.NewGuid(), OrderId = Guid.NewGuid(), Amount = 1000m };
        _dbContext.Payments.Add(payment);
        await _dbContext.SaveChangesAsync();

        var handler = new GetPaymentHandler(_dbContext);
        var result = await handler.Handle(new GetPaymentQuery(payment.Id), CancellationToken.None);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(payment.Id));
    }

    [Test]
    public void CreatePaymentValidator_NegativeAmount_FailsValidation()
    {
        var validator = new CreatePaymentValidator();
        var result = validator.Validate(new CreatePaymentCommand(Guid.NewGuid(), -50m));

        Assert.That(result.IsValid, Is.False);
    }
}
