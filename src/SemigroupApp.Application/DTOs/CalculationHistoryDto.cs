namespace SemigroupApp.Application.DTOs;

/// <summary>Saved numerical-semigroup calculation with all seven structural classifications.</summary>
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
    bool IsSaturated,
    bool IsMed,
    bool IsPerfect,
    bool IsTelescopic,
    DateTime CreatedAt);
