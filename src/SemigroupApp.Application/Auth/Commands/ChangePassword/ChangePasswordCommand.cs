using MediatR;

namespace SemigroupApp.Application.Auth.Commands.ChangePassword;

/// <summary>
/// Kullanıcının mevcut şifresini değiştirmek için kullanılan istek.
/// </summary>
/// <param name="OldPassword">
/// Kullanıcının mevcut şifresi.
/// </param>
/// <param name="NewPassword">
/// Kullanıcının belirlemek istediği yeni şifre.
/// </param>
/// <param name="ConfirmPassword">
/// Yeni şifrenin tekrar girilmiş hali.
/// </param>
public sealed record ChangePasswordCommand(
    string OldPassword,
    string NewPassword,
    string ConfirmPassword
) : IRequest<bool>;