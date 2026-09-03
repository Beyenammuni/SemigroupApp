using MediatR;

namespace SemigroupApp.Application.Auth.Commands.Login;

/// <summary>
/// Kullanıcının sisteme giriş yapması için kullanılan istek.
/// </summary>
/// <param name="Email">
/// Kullanıcının kayıtlı e-posta adresi.
/// </param>
/// <param name="Password">
/// Kullanıcının şifresi.
/// </param>
public sealed record LoginCommand(
    string Email,
    string Password
) : IRequest<LoginResponse>;