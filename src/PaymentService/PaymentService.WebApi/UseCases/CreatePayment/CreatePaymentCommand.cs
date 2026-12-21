using FluentValidation;
using MediatR;

namespace PaymentService.WebApi.UseCases.CreatePayment;

public record CreatePaymentCommand(Guid OrderId, decimal Amount) : IRequest<Guid>;

public class CreatePaymentValidator : AbstractValidator<CreatePaymentCommand>
{
    public CreatePaymentValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty().WithMessage("OrderId не может быть пустым");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Сумма платежа должна быть равна 0");
    }
}