using MediatR;

namespace SemigroupApp.Application.Auth.Commands.DeleteAccount;

/// <summary>
/// Kullanıcının hesabını silmek için kullanılan istek.
/// </summary>
/// <param name="Password">
/// Hesabı silme işlemini doğrulamak için kullanıcının mevcut şifresi.
/// </param>
public sealed record DeleteAccountCommand(
    string Password
) : IRequest<bool>;