using MediatR;
using OrderService.DataAccess.Postgres;
using OrderService.DataAccess.Postgres.Entities;
using OrderService.WebApi.Services;

namespace OrderService.WebApi.UseCases.CreateOrder;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly OrderDbContext _dbContext;
    private readonly IPaymentServiceClient _paymentClient;
    private readonly KafkaProducer _kafkaProducer;

    public CreateOrderHandler(
        OrderDbContext dbContext,
        IPaymentServiceClient paymentClient,
        KafkaProducer kafkaProducer)
    {
        _dbContext = dbContext;
        _paymentClient = paymentClient;
        _kafkaProducer = kafkaProducer;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var orderId = Guid.NewGuid();

        // 1. Обращаемся к PaymentService по HTTP через Refit для создания платежа
        var paymentResponse = await _paymentClient.CreatePaymentAsync(
            new CreatePaymentRequest(orderId, request.TotalPrice));

        // 2. Сохраняем заказ вместе с полученным PaymentId в PostgreSQL
        var order = new Order
        {
            Id = orderId,
            ProductName = request.ProductName,
            Quantity = request.Quantity,
            TotalPrice = request.TotalPrice,
            PaymentId = paymentResponse.PaymentId,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Orders.Add(order);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // 3. Отправляем уведомление о создании заказа в топик order-events
        await _kafkaProducer.ProduceAsync("order-events", new
        {
            OrderId = order.Id,
            PaymentId = order.PaymentId,
            ProductName = order.ProductName,
            TotalPrice = order.TotalPrice,
            Message = $"Создан заказ {order.Id} на товар '{order.ProductName}' ({order.Quantity} шт.), создан платёж {order.PaymentId}"
        });

        return order.Id;
    }
}
