namespace SemigroupApp.Application.Admin.Users.DTOs;

/// <summary>
/// Yöneticiler tarafından görüntülenebilen kullanıcı bilgilerini temsil eder.
/// </summary>
/// <param name="Id">
/// Kullanıcının benzersiz kimliği.
/// </param>
/// <param name="FullName">
/// Kullanıcının tam adı.
/// </param>
/// <param name="Email">
/// Kullanıcının e-posta adresi.
/// </param>
/// <param name="Role">
/// Kullanıcının rolü.
/// </param>
/// <param name="CreatedAt">
/// Kullanıcının oluşturulduğu tarih ve saat.
/// </param>
public sealed record AdminUserDto(
    int Id,
    string FullName,
    string Email,
    string Role,
    DateTime CreatedAt);