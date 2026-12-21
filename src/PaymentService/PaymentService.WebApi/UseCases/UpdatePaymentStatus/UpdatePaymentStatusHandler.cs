using MediatR;
using PaymentService.DataAccess.Postgres;
using PaymentService.DataAccess.Postgres.Entities;
using PaymentService.WebApi.Services;

namespace PaymentService.WebApi.UseCases.UpdatePaymentStatus;

public class UpdatePaymentStatusHandler : IRequestHandler<UpdatePaymentStatusCommand, bool>
{
    private readonly PaymentDbContext _dbContext;
    private readonly KafkaProducer _kafkaProducer;

    public UpdatePaymentStatusHandler(PaymentDbContext dbContext, KafkaProducer kafkaProducer)
    {
        _dbContext = dbContext;
        _kafkaProducer = kafkaProducer;
    }
    public async Task<bool> Handle(UpdatePaymentStatusCommand requset, CancellationToken cancellationToken)
    {
        var payment = await _dbContext.Payments.FindAsync(new object[] { requset.PaymentId}, cancellationToken);
        if (payment == null) return false;

        payment.Status = (PaymentStatus)requset.StatusId;
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _kafkaProducer.ProduceAsync("payment-events", new
        {
            PaymentId = payment.Id,
            OrderId = payment.OrderId,
            Status = payment.Status.ToString(),
            Message = $"Платеж {payment.Id} для заказа {payment.OrderId} перешел в статус {payment.Status}"
        });

        return true;
    }
}