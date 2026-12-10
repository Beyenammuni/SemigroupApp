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
        bool IsArf,
        bool IsSaturated,
        bool IsMed,
        bool IsPerfect,
        bool IsTelescopic)
    {
        public static CalculationValues Calculate(IEnumerable<int> generators)
        {
            var core = NumericalSemigroupCore.Create(generators.Select(value => (long)value));
            var classifications = core.Classifications;

            return new CalculationValues(
                core.InputGenerators.Select(value => checked((int)value)).ToArray(),
                checked((int)core.FrobeniusNumber),
                checked((int)core.ElementCount),
                checked((int)core.Genus),
                core.FundamentalGaps.Count,
                checked((int)core.SmallElementCount),
                classifications.Symmetric.IsMember,
                classifications.PseudoSymmetric.IsMember,
                classifications.Arf.IsMember,
                classifications.Saturated.IsMember,
                classifications.Med.IsMember,
                classifications.Perfect.IsMember,
                classifications.Telescopic.IsMember);
        }

        public CalculationResultDto ToResultDto() => new(
            Generators, FrobeniusNumber, ElementCount, GapCount,
            FundamentalGapCount, SmallElementCount, IsSymmetric,
            IsPseudoSymmetric, IsArf, IsSaturated, IsMed, IsPerfect, IsTelescopic);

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

        public CalculationHistoryDto ToHistoryDto(Calculation calculation)
        {
            var classifications = GetClassifications(Generators);
            return new CalculationHistoryDto(
                calculation.Id, Generators, FrobeniusNumber, ElementCount, GapCount,
                FundamentalGapCount, SmallElementCount, IsSymmetric, IsPseudoSymmetric,
                IsArf, classifications.Saturated.IsMember, classifications.Med.IsMember,
                classifications.Perfect.IsMember, classifications.Telescopic.IsMember,
                calculation.CreatedAt);
        }

        public AdminCalculationDto ToAdminDto(Calculation calculation)
        {
            var classifications = GetClassifications(Generators);
            return new AdminCalculationDto(
                calculation.Id, calculation.UserId, calculation.User.Email,
                calculation.User.FullName, Generators, FrobeniusNumber,
                ElementCount, GapCount, FundamentalGapCount, SmallElementCount,
                IsSymmetric, IsPseudoSymmetric, IsArf,
                classifications.Saturated.IsMember, classifications.Med.IsMember,
                classifications.Perfect.IsMember, classifications.Telescopic.IsMember,
                calculation.CreatedAt);
        }

        private static NumericalSemigroupClassifications GetClassifications(IEnumerable<int> generators) =>
            NumericalSemigroupCore.Create(generators.Select(value => (long)value)).Classifications;
    }
}
