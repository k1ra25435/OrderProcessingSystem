using MediatR;
using OrderService.DataAccess.Postgres.Entities;

namespace OrderService.WebApi.UseCases.GetOrder;

public record GetOrderQuery(Guid OrderId) : IRequest<Order?>;
