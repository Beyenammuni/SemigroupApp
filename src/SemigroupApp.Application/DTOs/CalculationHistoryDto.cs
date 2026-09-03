namespace SemigroupApp.Application.DTOs;

/// <summary>
/// Kaydedilmiş bir sayısal semigrup hesaplamasını temsil eder.
/// </summary>
/// <param name="Id">
/// Hesaplamanın benzersiz kimliği.
/// </param>
/// <param name="Generators">
/// Hesaplamada kullanılan üreteçler.
/// </param>
/// <param name="FrobeniusNumber">
/// Hesaplamanın Frobenius sayısı.
/// </param>
/// <param name="ElementCount">
/// Eleman sayısı.
/// </param>
/// <param name="GapCount">
/// Boşluk sayısı.
/// </param>
/// <param name="FundamentalGapCount">
/// Temel boşlukların sayısı.
/// </param>
/// <param name="SmallElementCount">
/// Küçük elemanların sayısı.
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
public sealed record CalculationHistoryDto(
    int Id,
    int[] Generators,
    int FrobeniusNumber,
    int ElementCount,
    int GapCount,
    int FundamentalGapCount,
    int SmallElementCount,
    bool IsSymmetric,
    bool IsPseudoSymmetric,
    bool IsArf,
    DateTime CreatedAt);