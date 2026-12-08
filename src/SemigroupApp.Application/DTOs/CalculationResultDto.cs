namespace SemigroupApp.Application.DTOs;

/// <summary>
/// Sayısal semigrup hesaplama sonucunu temsil eder.
/// </summary>
/// <param name="Generators">
/// Hesaplama sırasında kullanılan üreteçler.
/// </param>
/// <param name="FrobeniusNumber">
/// Sayısal semigrubun Frobenius sayısı.
/// </param>
/// <param name="ElementCount">
/// S kümesindeki [0, F] aralığının eleman sayısı.
/// </param>
/// <param name="GapCount">
/// Sayısal semigrubun boşluk sayısı.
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
public sealed record CalculationResultDto(
    int[] Generators,
    int FrobeniusNumber,
    int ElementCount,
    int GapCount,
    int FundamentalGapCount,
    int SmallElementCount,
    bool IsSymmetric,
    bool IsPseudoSymmetric,
    bool IsArf);
