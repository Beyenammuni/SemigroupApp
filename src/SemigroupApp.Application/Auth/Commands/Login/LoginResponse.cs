namespace SemigroupApp.Application.Auth.Commands.Login;

/// <summary>
/// Başarılı giriş veya token yenileme işleminin sonucunu temsil eder.
/// </summary>
/// <param name="AccessToken">
/// Kullanıcının API'ye erişmek için kullanacağı JWT erişim token'ı.
/// </param>
/// <param name="RefreshToken">
/// Yeni bir access token almak için kullanılacak refresh token.
/// </param>
public sealed record LoginResponse(
    string AccessToken,
    string RefreshToken
);