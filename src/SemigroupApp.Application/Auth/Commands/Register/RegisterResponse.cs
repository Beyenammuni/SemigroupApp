namespace SemigroupApp.Application.Auth.DTOs;

/// <summary>
/// Başarılı kullanıcı kayıt işleminin sonucunu temsil eder.
/// </summary>
/// <param name="Id">
/// Yeni oluşturulan kullanıcının benzersiz kimliği.
/// </param>
/// <param name="Message">
/// Kayıt işleminin sonucunu açıklayan mesaj.
/// </param>
public sealed record RegisterResponse(
    int Id,
    string Message);