using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SemigroupApp.Application.Admin.Calculations.DTOs;
using SemigroupApp.Application.Admin.Calculations.Queries.GetAllCalculations;
using SemigroupApp.Application.Admin.Statistics.DTOs;
using SemigroupApp.Application.Admin.Statistics.Queries.GetStatistics;
using SemigroupApp.Application.Admin.Users.Commands.ChangeUserRole;
using SemigroupApp.Application.Admin.Users.Commands.DeleteUser;
using SemigroupApp.Application.Admin.Users.DTOs;
using SemigroupApp.Application.Admin.Users.Queries.GetAllUsers;
using SemigroupApp.Application.Admin.Users.Queries.GetUserById;

namespace SemigroupApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminCalculationsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(
    typeof(IReadOnlyList<AdminCalculationDto>),
    StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<IReadOnlyList<AdminCalculationDto>>> GetAll(CancellationToken cancellationToken) 
        { 
           var result = await mediator.Send(new GetAllCalculationsQuery(), cancellationToken); 
            return Ok(result); 
        }    
    }
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(
    typeof(IReadOnlyList<AdminUserDto>),
    StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class AdminUsersController(
    IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<
            IReadOnlyList<AdminUserDto>>> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetAllUsersQuery(),
                cancellationToken);

            return Ok(result);
        }
        [HttpGet("{id:int}")]
        [ProducesResponseType(
    typeof(AdminUserDto),
    StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AdminUserDto>> GetById(
    int id,
    CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetAdminUserByIdQuery(id),
                cancellationToken);

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        [HttpPut("{id:int}/role")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangeRole(
    int id,
    [FromBody] string role,
    CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new ChangeUserRoleCommand(id, role),
                cancellationToken);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
    int id,
    CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new DeleteUserCommand(id),
                cancellationToken);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
    [ApiController]
    [Route("api/admin/statistics")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class AdminStatisticsController(
    IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<AdminStatisticsDto>> Get(
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                new GetAdminStatisticsQuery(),
                cancellationToken);

            return Ok(result);
        }
    }
}
