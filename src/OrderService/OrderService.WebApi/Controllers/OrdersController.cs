using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderService.WebApi.UseCases.CreateOrder;
using OrderService.WebApi.UseCases.DeleteOrder;
using OrderService.WebApi.UseCases.GetOrder;

namespace OrderService.WebApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(
        [FromBody] CreateOrderCommand command,
        [FromServices] IValidator<CreateOrderCommand> validator)
    {
        var validation = await validator.ValidateAsync(command);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var orderId = await _mediator.Send(command);
        return Ok(new { OrderId = orderId });
    }

    [HttpGet("{order_id:guid}")]
    public async Task<IActionResult> Get(Guid order_id)
    {
        var order = await _mediator.Send(new GetOrderQuery(order_id));
        if (order == null)
            return NotFound("Заказ не найден");

        return Ok(order);
    }

    [HttpDelete("{order_id:guid}")]
    public async Task<IActionResult> Delete(Guid order_id)
    {
        var deleted = await _mediator.Send(new DeleteOrderCommand(order_id));
        if (!deleted)
            return NotFound("Заказ не найден");

        return Ok("Заказ удалён");
    }
}
