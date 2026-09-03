namespace SemigroupApp.Application.Calculations.DTOs;

/// <summary>
/// Sayısal bir semigrup hesaplamak için kullanılan istek modeli.
/// </summary>
/// <param name="Generators">
/// Sayısal semigrubu oluşturan pozitif tam sayı üreteçleri.
/// </param>
public sealed record CreateCalculationRequest(
    int[] Generators);