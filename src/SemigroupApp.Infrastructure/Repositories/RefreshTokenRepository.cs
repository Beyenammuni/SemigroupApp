using Microsoft.EntityFrameworkCore;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Domain.Models;
using SemigroupApp.Infrastructure.Data;

namespace SemigroupApp.Infrastructure.Repositories;

public sealed class RefreshTokenRepository(
    ApplicationDbContext dbContext)
    : IRefreshTokenRepository
{
    public async Task AddAsync(RefreshToken refreshToken,
        CancellationToken cancellationToken = default)
    {
        await dbContext.RefreshTokens.AddAsync(refreshToken,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<RefreshToken?> GetByTokenAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(
                x => x.Token == token,
                cancellationToken);
    }
}