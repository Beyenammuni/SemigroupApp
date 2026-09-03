using MediatR;

namespace SemigroupApp.Application.Auth.Commands.ForgotPassword;

/// <summary>
/// Şifre sıfırlama işlemini başlatmak için kullanılan istek.
/// </summary>
/// <param name="Email">
/// Şifre sıfırlama bağlantısının gönderileceği e-posta adresi.
/// </param>
public sealed record ForgotPasswordCommand(
    string Email
) : IRequest;