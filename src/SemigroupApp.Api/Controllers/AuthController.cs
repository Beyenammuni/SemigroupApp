using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SemigroupApp.Application.Auth.Commands.ChangePassword;
using SemigroupApp.Application.Auth.Commands.DeleteAccount;
using SemigroupApp.Application.Auth.Commands.ForgotPassword;
using SemigroupApp.Application.Auth.Commands.Login;
using SemigroupApp.Application.Auth.Commands.Refresh;
using SemigroupApp.Application.Auth.Commands.Register;
using SemigroupApp.Application.Auth.Commands.ResetPassword;
using SemigroupApp.Application.Auth.DTOs;

namespace SemigroupApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IMediator mediator) : ControllerBase
    {
        [HttpPost("register")]
        [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(
     RegisterCommand command,
     CancellationToken cancellationToken)
        {
            var userId = await mediator.Send(
                command,
                cancellationToken);

            return Ok(new RegisterResponse(
                userId,
                "Kullanıcı başarıyla kaydedildi."));
        }
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(LoginCommand command,
       CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                command,
                cancellationToken);

            return Ok(result);
        }

        [HttpPost("refreshToken")]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh(
    RefreshTokenCommand command,
    CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                command,
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult Me()
        {
            return Ok(new
            {
                IsAuthenticated = User.Identity?.IsAuthenticated,
                NameIdentifier = User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                Sub = User.FindFirst(
                    System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value,
                Email = User.FindFirst(
                    System.Security.Claims.ClaimTypes.Email)?.Value
            });
        }
        [HttpPost("forgot-password")]
        [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ForgotPassword(
            ForgotPasswordCommand command,
            CancellationToken cancellationToken)
        {
            await mediator.Send(
                command,
                cancellationToken);

            return Ok(new MessageResponse(
                "E-posta adresi mevcutsa, şifre sıfırlama bağlantısı gönderilmiştir."));
        }

        [HttpPost("reset-password")]
        [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResetPassword(
     ResetPasswordCommand command,
     CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                command,
                cancellationToken);

            if (!result)
            {
                return BadRequest(new
                {
                    message = "Geçersiz veya süresi dolmuş sıfırlama token."
                });
            }

            return Ok(new MessageResponse(
                "Şifre sıfırlama işlemi başarıyla tamamlandı."));
        }

        [HttpPost("change-password")]
        [Authorize]
        [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ChangePassword(
     ChangePasswordCommand command,
     CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                command,
                cancellationToken);

            if (!result)
            {
                return BadRequest(new
                {
                    message = "Şifre hatalı."
                });
            }

            return Ok(new MessageResponse(
                "Şifre başarıyla değiştirildi."));
        }

        [HttpDelete("account")]
[Authorize]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeleteAccount(
    DeleteAccountCommand command,
    CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                command,
                cancellationToken);

            if (!result)
            {
                return BadRequest(new
                {
                    message = "Şifre veya kullanıcı hatalı."
                });
            }

            return NoContent();
        }

    }
}
