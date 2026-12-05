namespace SemigroupApp.Application.Calculations.Engine;

/// <summary>
/// Derives gap-related invariants from the Apéry set.
/// Definitions follow the NumericalSgps package conventions.
/// </summary>
internal static class NumericalSemigroupInvariants
{
    internal sealed record Result(
        long[] Gaps,
        long[] PseudoFrobeniusNumbers,
        long[] FundamentalGaps);

    internal static Result Calculate(
        IReadOnlyList<long> aperySet,
        IReadOnlyList<long> minimalGenerators,
        long multiplicity,
        long frobeniusNumber)
    {
        ArgumentNullException.ThrowIfNull(aperySet);
        ArgumentNullException.ThrowIfNull(minimalGenerators);

        if (multiplicity <= 0 || aperySet.Count != multiplicity)
            throw new ArgumentException("The Apéry set must contain one entry per residue.");

        if (frobeniusNumber < 0)
            return new Result([], [], []);

        var gaps = new List<long>();

        for (var residue = 0; residue < aperySet.Count; residue++)
        {
            for (var value = aperySet[residue] - multiplicity; value >= 0; value -= multiplicity)
                gaps.Add(value);
        }

        gaps.Sort();

        var pseudoFrobenius = new List<long>();
        var fundamental = new List<long>();

        foreach (var gap in gaps)
        {
            var isPseudoFrobenius = true;

            foreach (var generator in minimalGenerators)
            {
                // Every integer greater than the Frobenius number belongs to S.
                if (generator > frobeniusNumber - gap)
                    continue;

                if (!Contains(aperySet, multiplicity, gap + generator))
                {
                    isPseudoFrobenius = false;
                    break;
                }
            }

            if (isPseudoFrobenius)
                pseudoFrobenius.Add(gap);

            // A gap x is fundamental iff 2x and 3x both belong to S.
            // Values above F are automatically in S, avoiding multiplication overflow.
            var twiceInSemigroup =
                gap > frobeniusNumber / 2 ||
                Contains(aperySet, multiplicity, gap * 2);

            var thriceInSemigroup =
                gap > frobeniusNumber / 3 ||
                Contains(aperySet, multiplicity, gap * 3);

            if (twiceInSemigroup && thriceInSemigroup)
                fundamental.Add(gap);
        }

        return new Result(gaps.ToArray(), pseudoFrobenius.ToArray(), fundamental.ToArray());
    }

    private static bool Contains(
        IReadOnlyList<long> aperySet,
        long multiplicity,
        long value)
    {
        var residue = (int)(value % multiplicity);
        return value >= aperySet[residue];
    }
}
