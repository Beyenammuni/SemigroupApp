namespace SemigroupApp.Application.Admin.Calculations.DTOs;

/// <summary>
/// Yöneticiler tarafından görüntülenebilen hesaplama bilgilerini temsil eder.
/// </summary>
/// <param name="Id">
/// Hesaplamanın benzersiz kimliği.
/// </param>
/// <param name="UserId">
/// Hesaplamayı gerçekleştiren kullanıcının kimliği.
/// </param>
/// <param name="UserEmail">
/// Hesaplamayı gerçekleştiren kullanıcının e-posta adresi.
/// </param>
/// <param name="UserFullName">
/// Hesaplamayı gerçekleştiren kullanıcının tam adı.
/// </param>
/// <param name="Generators">
/// Hesaplamada kullanılan üreteçler.
/// </param>
/// <param name="FrobeniusNumber">
/// Hesaplamanın Frobenius sayısı.
/// </param>
/// <param name="ElementCount">
/// S kümesindeki [0, F] aralığının eleman sayısı.
/// </param>
/// <param name="GapCount">
/// Boşluk sayısı.
/// </param>
/// <param name="FundamentalGapCount">
/// Temel boşlukların sayısı.
/// </param>
/// <param name="SmallElementCount">
/// GAP/NumericalSgps tanımına göre iletkenden küçük veya iletkene eşit küçük elemanların sayısı.
/// </param>
/// <param name="IsSymmetric">
/// Semigrubun simetrik olup olmadığını belirtir.
/// </param>
/// <param name="IsPseudoSymmetric">
/// Semigrubun pseudo-simetrik olup olmadığını belirtir.
/// </param>
/// <param name="IsArf">
/// Semigrubun Arf olup olmadığını belirtir.
/// </param>
/// <param name="CreatedAt">
/// Hesaplamanın oluşturulduğu tarih ve saat.
/// </param>
public sealed record AdminCalculationDto(
    int Id,
    int UserId,
    string UserEmail,
    string UserFullName,
    int[] Generators,
    int FrobeniusNumber,
    int ElementCount,
    int GapCount,
    int FundamentalGapCount,
    int SmallElementCount,
    bool IsSymmetric,
    bool IsPseudoSymmetric,
    bool IsArf,
    DateTime CreatedAt
);
