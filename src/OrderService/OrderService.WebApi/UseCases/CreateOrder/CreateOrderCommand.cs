using FluentValidation;
using MediatR;

namespace OrderService.WebApi.UseCases.CreateOrder;

public record CreateOrderCommand(string ProductName, int Quantity, decimal TotalPrice) : IRequest<Guid>;

public class CreateOrderValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.ProductName).NotEmpty().WithMessage("Название товара не может быть пустым");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("Количество (шт.) должно быть больше 0");
        RuleFor(x => x.TotalPrice).GreaterThan(0).WithMessage("Сумма заказа должна быть больше 0");
    }
}
