using MediatR;

namespace OrderService.WebApi.UseCases.DeleteOrder;

public record DeleteOrderCommand(Guid OrderId) : IRequest<bool>;
