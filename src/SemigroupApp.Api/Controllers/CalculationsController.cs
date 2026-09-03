using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SemigroupApp.Application.Calculations.Commands.CreateCalculation;
using SemigroupApp.Application.Calculations.Commands.DeleteCalculation;
using SemigroupApp.Application.Calculations.Commands.UpdateCalculation;
using SemigroupApp.Application.Calculations.DTOs;
using SemigroupApp.Application.Calculations.Queries.GetCalculationById;
using SemigroupApp.Application.Calculations.Queries.GetMyHistory;
using SemigroupApp.Application.DTOs;

namespace SemigroupApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CalculationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public CalculationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CalculationResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CalculationResultDto>> Create(
        CreateCalculationRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCalculationCommand(request.Generators);

        var result = await _mediator.Send(command,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("history")]
    [Authorize]
    [ProducesResponseType(
    typeof(IReadOnlyList<CalculationHistoryDto>),
    StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<CalculationHistoryDto>>> GetMyHistory(
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetMyHistoryQuery(),
            cancellationToken);

        return Ok(result);
    }
    [HttpGet("{id:int}")]
    [Authorize]
    [ProducesResponseType(
    typeof(CalculationHistoryDto),
    StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CalculationHistoryDto>> GetById(
    int id,
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetCalculationByIdQuery(id),
            cancellationToken);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }
    [HttpDelete("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
    int id,
    CancellationToken cancellationToken)
    {
        var deleted = await _mediator.Send(
            new DeleteCalculationCommand(id),
            cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(
    typeof(CalculationResultDto),
    StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CalculationResultDto>> Update(
        int id,
        CreateCalculationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new UpdateCalculationCommand(
                id,
                request.Generators),
            cancellationToken);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

}