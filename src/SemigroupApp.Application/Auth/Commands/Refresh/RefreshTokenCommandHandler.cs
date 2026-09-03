using MediatR;
using SemigroupApp.Application.Auth.Commands.Login;
using SemigroupApp.Application.Common.Interfaces;

namespace SemigroupApp.Application.Auth.Commands.Refresh;

public sealed class RefreshTokenCommandHandler(
    IRefreshTokenRepository refreshTokenRepository,
    IJwtService jwtService)
    : IRequestHandler<RefreshTokenCommand, LoginResponse>
{
    public async Task<LoginResponse> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        var refreshToken =
            await refreshTokenRepository.GetByTokenAsync(
                request.RefreshToken,
                cancellationToken);

        if (refreshToken is null)
        {
            throw new UnauthorizedAccessException(
                "Keçersiz refresh token.");
        }

        if (refreshToken.RevokedAt.HasValue)
        {
            throw new UnauthorizedAccessException(
                "Refresh token iptal edildi.");
        }

        if (refreshToken.ExpiresAt <= DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException(
                "Refresh token süresi doldu.");
        }

        var accessToken = jwtService.GenerateAccessToken(
            refreshToken.User.Id,
            refreshToken.User.Email,
            refreshToken.User.Role);

        return new LoginResponse(
            accessToken,
            refreshToken.Token);
    }
}