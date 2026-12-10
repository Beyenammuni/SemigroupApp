namespace SemigroupApp.Application.DTOs;

/// <summary>
/// Result of calculating a numerical semigroup, including all seven research classifications.
/// </summary>
public sealed record CalculationResultDto(
    int[] Generators,
    int FrobeniusNumber,
    int ElementCount,
    int GapCount,
    int FundamentalGapCount,
    int SmallElementCount,
    bool IsSymmetric,
    bool IsPseudoSymmetric,
    bool IsArf,
    bool IsSaturated,
    bool IsMed,
    bool IsPerfect,
    bool IsTelescopic);
