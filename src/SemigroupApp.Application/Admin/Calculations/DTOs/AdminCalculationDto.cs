namespace SemigroupApp.Application.Admin.Calculations.DTOs;

/// <summary>Calculation details visible to administrators, including all seven classifications.</summary>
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
    bool IsSaturated,
    bool IsMed,
    bool IsPerfect,
    bool IsTelescopic,
    DateTime CreatedAt);
