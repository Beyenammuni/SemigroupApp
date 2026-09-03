using Microsoft.EntityFrameworkCore;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Domain.Models;
using SemigroupApp.Infrastructure.Data;

namespace SemigroupApp.Infrastructure.Repositories;

public sealed class PasswordResetTokenRepository(
    ApplicationDbContext dbContext)
    : IPasswordResetTokenRepository
{
    public async Task AddAsync(
        PasswordResetToken token,
        CancellationToken cancellationToken)
    {
        await dbContext.PasswordResetTokens.AddAsync(
            token,
            cancellationToken);

        await dbContext.SaveChangesAsync(
            cancellationToken);
    }

    public async Task<PasswordResetToken?> GetByTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken)
    {
        return await dbContext.PasswordResetTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(
                x => x.TokenHash == tokenHash,
                cancellationToken);
    }

    public async Task InvalidateUserTokensAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var tokens = await dbContext.PasswordResetTokens
            .Where(x =>
                x.UserId == userId &&
                x.UsedAt == null &&
                x.ExpiresAt > DateTime.UtcNow)
            .ToListAsync(cancellationToken);

        foreach (var token in tokens)
        {
            token.UsedAt = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync(
            cancellationToken);
    }
    public async Task<bool> UpdateAsync(
    PasswordResetToken token,
    CancellationToken cancellationToken)
    {
        dbContext.PasswordResetTokens.Update(token);

        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}