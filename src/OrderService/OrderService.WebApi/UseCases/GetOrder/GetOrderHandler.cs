using MediatR;
using OrderService.DataAccess.Postgres;
using OrderService.DataAccess.Postgres.Entities;

namespace OrderService.WebApi.UseCases.GetOrder;

public class GetOrderHandler : IRequestHandler<GetOrderQuery, Order?>
{
    private readonly OrderDbContext _dbContext;

    public GetOrderHandler(OrderDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Order?> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        return await _dbContext.Orders.FindAsync(new object[] { request.OrderId }, cancellationToken);
    }
}
