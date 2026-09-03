namespace SemigroupApp.Application.Auth.DTOs;

/// <summary>
/// İşlem sonucunu açıklayan mesajı temsil eder.
/// </summary>
/// <param name="Message">
/// İşlem sonucunu açıklayan mesaj.
/// </param>
public sealed record MessageResponse(
    string Message);