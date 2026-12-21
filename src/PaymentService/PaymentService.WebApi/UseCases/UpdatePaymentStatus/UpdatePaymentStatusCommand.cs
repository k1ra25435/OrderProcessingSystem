using MediatR;

namespace PaymentService.WebApi.UseCases.UpdatePaymentStatus;

public record UpdatePaymentStatusCommand(Guid PaymentId, int StatusId) : IRequest<bool>;
