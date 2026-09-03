
using SemigroupApp.Domain.Models;

namespace SemigroupApp.Application.Common.Interfaces;

public interface IPasswordResetTokenRepository
{
    Task AddAsync(
        PasswordResetToken token,
        CancellationToken cancellationToken);

    Task<PasswordResetToken?> GetByTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken);

    Task InvalidateUserTokensAsync(
        int userId,
        CancellationToken cancellationToken);
    Task<bool> UpdateAsync(
       PasswordResetToken token,
       CancellationToken cancellationToken);
}
