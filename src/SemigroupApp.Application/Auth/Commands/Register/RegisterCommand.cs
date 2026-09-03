using MediatR;

namespace SemigroupApp.Application.Auth.Commands.Register;

/// <summary>
/// Yeni bir kullanıcı hesabı oluşturmak için kullanılan istek.
/// </summary>
/// <param name="Username">
/// Kullanıcının kullanıcı adı.
/// </param>
/// <param name="FullName">
/// Kullanıcının tam adı.
/// </param>
/// <param name="Email">
/// Kullanıcının e-posta adresi.
/// </param>
/// <param name="Password">
/// Kullanıcının belirleyeceği şifre.
/// </param>
/// <param name="ConfirmPassword">
/// Şifrenin doğrulama amacıyla tekrar girilmiş hali.
/// </param>
public sealed record RegisterCommand(
    string Username,
    string FullName,
    string Email,
    string Password,
    string ConfirmPassword
) : IRequest<int>;