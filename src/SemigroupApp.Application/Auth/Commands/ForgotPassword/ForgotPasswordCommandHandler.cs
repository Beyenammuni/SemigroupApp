using System.Security.Cryptography;
using System.Text;
using MediatR;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Domain.Models;

namespace SemigroupApp.Application.Auth.Commands.ForgotPassword;

public sealed class ForgotPasswordCommandHandler(
    IUserRepository userRepository,
    IPasswordResetTokenRepository passwordResetTokenRepository,
    IEmailService emailService)
    : IRequestHandler<ForgotPasswordCommand>
{
    public async Task Handle(
        ForgotPasswordCommand request,
        CancellationToken cancellationToken)
    {
        var email = request.Email
            .Trim()
            .ToLowerInvariant();

        var user = await userRepository.GetByEmailAsync(email,
            cancellationToken);

        if (user is null)
        {
            return;
        }

        await passwordResetTokenRepository
            .InvalidateUserTokensAsync(
                user.Id,
                cancellationToken);

        var resetToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(32));

        var tokenHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(resetToken)));

        var token = new PasswordResetToken
        {
            UserId = user.Id,
            TokenHash = tokenHash,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30),
            CreatedAt = DateTime.UtcNow
        };

        await passwordResetTokenRepository.AddAsync(
            token,
            cancellationToken);

        await emailService.SendPasswordResetEmailAsync(
            user.Email,
            resetToken,
            cancellationToken);
    }
}

