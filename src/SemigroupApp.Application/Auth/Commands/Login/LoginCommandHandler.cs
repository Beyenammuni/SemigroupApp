using MediatR;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Application.Common.Security;
using SemigroupApp.Domain.Models;

namespace SemigroupApp.Application.Auth.Commands.Login;

public sealed class LoginCommandHandler(
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IJwtService jwtService,
    IPasswordHasher passwordHasher)
    : IRequestHandler<LoginCommand, LoginResponse>
{
    public async Task<LoginResponse> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var email = request.Email
            .Trim()
            .ToLowerInvariant();

        var user = await userRepository.GetByEmailAsync(
            email,
            cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedAccessException(
                "Keçersiz email veya şifra.");
        }

        var passwordValid = passwordHasher.Verify(
            request.Password,
            user.PasswordHash);

        if (!passwordValid)
        {
            throw new UnauthorizedAccessException(
                "Keçersiz email veya şifra.");
        }

        var accessToken = jwtService.GenerateAccessToken(
            user.Id,
            user.Email,
            user.Role);

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = RefreshTokenGenerator.Generate(),
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        await refreshTokenRepository.AddAsync(
            refreshToken,
            cancellationToken);

        return new LoginResponse(
            accessToken,
            refreshToken.Token);
    }
}