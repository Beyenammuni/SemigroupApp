using MediatR;

namespace SemigroupApp.Application.Auth.Commands.ResetPassword;

/// <summary>
/// Şifre sıfırlama işlemini tamamlamak için kullanılan istek.
/// </summary>
/// <param name="Token">
/// Şifre sıfırlama işlemi için gönderilen doğrulama token'ı.
/// </param>
/// <param name="NewPassword">
/// Kullanıcının belirlemek istediği yeni şifre.
/// </param>
/// <param name="ConfirmPassword">
/// Yeni şifrenin tekrar girilmiş hali.
/// </param>
public sealed record ResetPasswordCommand(
    string Token,
    string NewPassword,
    string ConfirmPassword
) : IRequest<bool>;