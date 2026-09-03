namespace SemigroupApp.Application.Admin.Statistics.DTOs;

/// <summary>
/// Uygulamaya ait yönetici istatistiklerini temsil eder.
/// </summary>
/// <param name="TotalUsers">
/// Sistemde kayıtlı toplam kullanıcı sayısı.
/// </param>
/// <param name="TotalCalculations">
/// Sistemde gerçekleştirilen toplam hesaplama sayısı.
/// </param>
/// <param name="CalculationsToday">
/// Bugün gerçekleştirilen hesaplama sayısı.
/// </param>
public sealed record AdminStatisticsDto(
    int TotalUsers,
    int TotalCalculations,
    int CalculationsToday);