using System.Security.Cryptography;
using System.Text;
using MediatR;
using SemigroupApp.Application.Common.Interfaces;

namespace SemigroupApp.Application.Auth.Commands.ResetPassword;

public sealed class ResetPasswordCommandHandler(
    IPasswordResetTokenRepository passwordResetTokenRepository,
    IPasswordHasher passwordHasher)
    : IRequestHandler<ResetPasswordCommand, bool>
{
    public async Task<bool> Handle(
        ResetPasswordCommand request,
        CancellationToken cancellationToken)
    {
        var tokenRquest = Uri.UnescapeDataString(request.Token);
        var tokenHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(tokenRquest)));

        var resetToken =
            await passwordResetTokenRepository.GetByTokenHashAsync(
                tokenHash,
                cancellationToken);

        if (resetToken is null)
        {
            return false;
        }

        if (resetToken.UsedAt is not null)
        {
            return false;
        }

        if (resetToken.ExpiresAt <= DateTime.UtcNow)
        {
            return false;
        }

        resetToken.User.PasswordHash =
            passwordHasher.Hash(request.NewPassword);

        resetToken.UsedAt = DateTime.UtcNow;

        return await passwordResetTokenRepository.UpdateAsync(
            resetToken,
            cancellationToken);
    }
}
