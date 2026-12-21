using MediatR;
using PaymentService.DataAccess.Postgres.Entities;

namespace PaymentService.WebApi.UseCases.GetPayment;

public record GetPaymentQuery(Guid PaymentId) : IRequest<Payment?>;
