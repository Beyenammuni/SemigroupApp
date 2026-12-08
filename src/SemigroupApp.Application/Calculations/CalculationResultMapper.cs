using System.Text.Json;
using SemigroupApp.Application.Admin.Calculations.DTOs;
using SemigroupApp.Application.Calculations.Engine;
using SemigroupApp.Application.DTOs;
using SemigroupApp.Domain.Models;

namespace SemigroupApp.Application.Calculations;

/// <summary>Maps the deterministic numerical-semigroup core to API and persistence models.</summary>
internal static class CalculationResultMapper
{
    internal sealed record CalculationValues(
        int[] Generators,
        int FrobeniusNumber,
        int ElementCount,
        int GapCount,
        int FundamentalGapCount,
        int SmallElementCount,
        bool IsSymmetric,
        bool IsPseudoSymmetric,
        bool IsArf)
    {
        public static CalculationValues Calculate(IEnumerable<int> generators)
        {
            var core = NumericalSemigroupCore.Create(generators.Select(value => (long)value));
            var classifications = core.Classifications;
            var frobenius = checked((int)core.FrobeniusNumber);
            var genus = checked((int)core.Genus);
            // Number of semigroup elements in [0, F], matching the historical API's
            // summary field (which includes zero and excludes values above F).
            var elementsThroughF = checked(frobenius + 1 - genus);

            return new CalculationValues(
                core.InputGenerators.Select(value => checked((int)value)).ToArray(),
                frobenius,
                elementsThroughF,
                genus,
                core.FundamentalGaps.Count,
                elementsThroughF,
                classifications.Symmetric.IsMember,
                classifications.PseudoSymmetric.IsMember,
                classifications.Arf.IsMember);
        }

        public CalculationResultDto ToResultDto() => new(
            Generators, FrobeniusNumber, ElementCount, GapCount,
            FundamentalGapCount, SmallElementCount, IsSymmetric,
            IsPseudoSymmetric, IsArf);

        public void ApplyTo(Calculation calculation)
        {
            calculation.GeneratorsJson = JsonSerializer.Serialize(Generators);
            calculation.FrobeniusNumber = FrobeniusNumber;
            calculation.ElementCount = ElementCount;
            calculation.GapCount = GapCount;
            calculation.FundamentalGapCount = FundamentalGapCount;
            calculation.SmallElementCount = SmallElementCount;
            calculation.IsSymmetric = IsSymmetric;
            calculation.IsPseudoSymmetric = IsPseudoSymmetric;
            calculation.IsArf = IsArf;
        }

        public CalculationHistoryDto ToHistoryDto(Calculation calculation) => new(
            calculation.Id, Generators, FrobeniusNumber, ElementCount, GapCount,
            FundamentalGapCount, SmallElementCount, IsSymmetric,
            IsPseudoSymmetric, IsArf, calculation.CreatedAt);

        public AdminCalculationDto ToAdminDto(Calculation calculation) => new(
            calculation.Id, calculation.UserId, calculation.User.Email,
            calculation.User.FullName, Generators, FrobeniusNumber,
            ElementCount, GapCount, FundamentalGapCount, SmallElementCount,
            IsSymmetric, IsPseudoSymmetric, IsArf, calculation.CreatedAt);
    }
}
