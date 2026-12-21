using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PaymentService.WebApi.UseCases.CreatePayment;
using PaymentService.WebApi.UseCases.GetPayment;
using PaymentService.WebApi.UseCases.UpdatePaymentStatus;

namespace PaymentService.WebApi.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(
        [FromBody] CreatePaymentCommand command,
        [FromServices] IValidator<CreatePaymentCommand> validator)
    {
        var validation = await validator.ValidateAsync(command);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));
        
        var paymentId = await _mediator.Send(command);
        return Ok(new { paymentId = paymentId});
    }
    
    [HttpPut("updateStatus/{paymentId:guid}/{statusId:int}")]
    public async Task<IActionResult> UpdateStatus(Guid paymentId, int statusId)
    {
        var updated = await _mediator.Send(new UpdatePaymentStatusCommand(paymentId, statusId));
        if (!updated)
            return NotFound("Не найден платеж");

        return Ok("Статус обновлен");
    }

    [HttpGet("get/{PaymentId:guid}")]
    public async Task<IActionResult> Get(Guid paymentId)
    {
        var payment = await _mediator.Send(new GetPaymentQuery(paymentId));
        if (payment == null)
            return NotFound("Платеж не найден");

        return Ok(payment);
    }
    
}
    
