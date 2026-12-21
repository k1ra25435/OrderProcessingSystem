using MediatR;
using PaymentService.DataAccess.Postgres;
using PaymentService.DataAccess.Postgres.Entities;

namespace PaymentService.WebApi.UseCases.GetPayment;

public class GetPaymentHandler : IRequestHandler<GetPaymentQuery, Payment?>
{
    private readonly PaymentDbContext _dbContext;

    public GetPaymentHandler(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Payment> Handle(GetPaymentQuery request, CancellationToken cancellationToken)
    {
        return await _dbContext.Payments.FindAsync(new object[] { request.PaymentId }, cancellationToken);
    }
}