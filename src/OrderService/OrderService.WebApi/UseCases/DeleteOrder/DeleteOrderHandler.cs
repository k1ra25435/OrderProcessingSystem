using MediatR;
using OrderService.DataAccess.Postgres;

namespace OrderService.WebApi.UseCases.DeleteOrder;

public class DeleteOrderHandler : IRequestHandler<DeleteOrderCommand, bool>
{
    private readonly OrderDbContext _dbContext;

    public DeleteOrderHandler(OrderDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _dbContext.Orders.FindAsync(new object[] { request.OrderId }, cancellationToken);
        if (order == null) return false;

        _dbContext.Orders.Remove(order);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
