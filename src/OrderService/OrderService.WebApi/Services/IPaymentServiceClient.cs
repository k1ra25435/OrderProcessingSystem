using Refit;

namespace OrderService.WebApi.Services;

public record CreatePaymentRequest(Guid OrderId, decimal Amount);
public record CreatePaymentResponse(Guid PaymentId);

public interface IPaymentServiceClient
{
    [Post("/api/payments/create")]
    Task<CreatePaymentResponse> CreatePaymentAsync([Body] CreatePaymentRequest request);
}
