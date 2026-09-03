using MediatR;
using SemigroupApp.Application.Auth.Commands.Login;

namespace SemigroupApp.Application.Auth.Commands.Refresh;

/// <summary>
/// Yeni bir access token almak için kullanılan refresh token isteği.
/// </summary>
/// <param name="RefreshToken">
/// Kullanıcıya daha önce verilen geçerli refresh token.
/// </param>
public sealed record RefreshTokenCommand(
    string RefreshToken
) : IRequest<LoginResponse>;