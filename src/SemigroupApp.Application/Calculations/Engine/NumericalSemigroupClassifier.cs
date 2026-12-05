namespace SemigroupApp.Application.Calculations.Engine;

/// <summary>
/// A classification decision with a compact, independently checkable witness.
/// Witness fields are populated for negative decisions whenever the definition
/// supplies a finite counterexample.
/// </summary>
public sealed record ClassificationDecision(
    bool IsMember,
    string Explanation,
    long? WitnessValue = null,
    long? WitnessX = null,
    long? WitnessY = null,
    int? WitnessIndex = null,
    long? WitnessComplement = null,
    long? WitnessGcd = null,
    long? WitnessRequiredValue = null,
    IReadOnlyList<long>? WitnessValues = null);

public sealed record NumericalSemigroupClassifications(
    ClassificationDecision Symmetric,
    ClassificationDecision PseudoSymmetric,
    ClassificationDecision Med,
    ClassificationDecision Arf,
    ClassificationDecision Saturated,
    ClassificationDecision Perfect,
    ClassificationDecision Telescopic);

/// <summary>
/// Implements the seven predicates using the exact criteria stated in
/// Table 2 of the user's research proposal.
/// </summary>
public static class NumericalSemigroupClassifier
{
    public static NumericalSemigroupClassifications Classify(NumericalSemigroupCore semigroup)
    {
        ArgumentNullException.ThrowIfNull(semigroup);

        return new NumericalSemigroupClassifications(
            CheckSymmetric(semigroup),
            CheckPseudoSymmetric(semigroup),
            CheckMed(semigroup),
            CheckArf(semigroup),
            CheckSaturated(semigroup),
            CheckPerfect(semigroup),
            CheckTelescopic(semigroup));
    }

    private static ClassificationDecision CheckSymmetric(NumericalSemigroupCore s)
    {
        foreach (var gap in s.Gaps)
        {
            var complement = s.FrobeniusNumber - gap;
            if (complement >= 0 && !Contains(s, complement))
                return new(false,
                    $"Not symmetric: both {gap} and F-gap={complement} are gaps.",
                    WitnessValue: gap,
                    WitnessComplement: complement);
        }

        return new(true, "Symmetric: every gap h has F-h in the semigroup.");
    }

    private static ClassificationDecision CheckPseudoSymmetric(NumericalSemigroupCore s)
    {
        if (s.FrobeniusNumber < 0)
            return new(false, "Pseudo-symmetry requires a nonnegative even Frobenius number.");

        if (s.FrobeniusNumber % 2 != 0)
            return new(false, "Pseudo-symmetric semigroups require an even Frobenius number.");

        var midpoint = s.FrobeniusNumber / 2;
        if (Contains(s, midpoint))
            return new(false, $"The required midpoint F/2={midpoint} must be a gap.", WitnessValue: midpoint);

        foreach (var gap in s.Gaps)
        {
            if (gap == midpoint)
                continue;

            var complement = s.FrobeniusNumber - gap;
            if (complement >= 0 && !Contains(s, complement))
                return new(false,
                    $"The gap {gap} has a gap complement {complement}, other than the permitted midpoint.",
                    WitnessValue: gap,
                    WitnessComplement: complement);
        }

        return new(true, $"Pseudo-symmetric: F is even, F/2={midpoint} is the unique unpaired gap.");
    }

    private static ClassificationDecision CheckMed(NumericalSemigroupCore s)
    {
        if (s.MinimalGenerators.Count == s.Multiplicity)
            return new(true, "MED: embedding dimension equals multiplicity.");

        return new(false,
            $"Not MED: embedding dimension {s.MinimalGenerators.Count} differs from multiplicity {s.Multiplicity}.");
    }

    private static ClassificationDecision CheckArf(NumericalSemigroupCore s)
    {
        for (long x = 0; x < s.Conductor; x++)
        {
            if (!Contains(s, x))
                continue;

            for (long y = 0; y <= x; y++)
            {
                if (!Contains(s, y))
                    continue;

                var value = checked(2 * x - y);
                if (!Contains(s, value))
                    return new(false,
                        $"Arf condition fails: 2*{x}-{y}={value} is not in S.",
                        WitnessValue: value, WitnessX: x, WitnessY: y);
            }
        }

        return new(true, "Arf: for all x,y in S with x>=y and x<c, 2x-y belongs to S.");
    }

    private static ClassificationDecision CheckSaturated(NumericalSemigroupCore s)
    {
        foreach (var value in s.MinimalGenerators)
        {
            // The gcd of all positive S-elements <= value equals the gcd of
            // minimal generators <= value.
            var gcd = 0L;
            foreach (var generator in s.MinimalGenerators)
            {
                if (generator <= value)
                    gcd = GreatestCommonDivisor(gcd, generator);
            }

            var required = checked(value + gcd);
            if (!Contains(s, required))
                return new(false,
                    $"Saturated condition fails at s={value}: dS(s)={gcd}, but s+dS(s)={required} is not in S.",
                    WitnessValue: value,
                    WitnessGcd: gcd,
                    WitnessRequiredValue: required);
        }

        // dS(s) is constant between consecutive minimal generators. The
        // predicate s+dS(s) in S can change at semigroup elements, so test
        // every positive semigroup element below the conductor.
        for (long value = 1; value < s.Conductor; value++)
        {
            if (!Contains(s, value) || s.MinimalGenerators.Contains(value))
                continue;

            var gcd = 0L;
            foreach (var generator in s.MinimalGenerators)
                if (generator <= value)
                    gcd = GreatestCommonDivisor(gcd, generator);

            var required = checked(value + gcd);
            if (!Contains(s, required))
                return new(false,
                    $"Saturated condition fails at s={value}: dS(s)={gcd}, but s+dS(s)={required} is not in S.",
                    WitnessValue: value,
                    WitnessGcd: gcd,
                    WitnessRequiredValue: required);
        }

        return new(true, "Saturated: every positive s<c in S satisfies s+dS(s) in S.");
    }

    private static ClassificationDecision CheckPerfect(NumericalSemigroupCore s)
    {
        var isolated = s.Gaps
            .Where(h => h > 0 && Contains(s, h - 1) && Contains(s, h + 1))
            .ToArray();

        return isolated.Length == 0
            ? new(true, "Perfect: there are no isolated gaps.")
            : new(false,
                $"Not perfect: isolated gaps are {string.Join(", ", isolated)}.",
                WitnessValue: isolated[0],
                WitnessValues: isolated);
    }

    private static ClassificationDecision CheckTelescopic(NumericalSemigroupCore s)
    {
        var generators = s.MinimalGenerators;
        if (generators.Count <= 1)
            return new(true, "A one-generator numerical semigroup is telescopic.");

        var prefixGcd = generators[0];

        for (var i = 1; i < generators.Count; i++)
        {
            var currentGcd = GreatestCommonDivisor(prefixGcd, generators[i]);
            var target = generators[i] / currentGcd;

            var dividedPrefix = generators.Take(i)
                .Select(generator => generator / prefixGcd)
                .ToArray();

            var prefixSemigroup = NumericalSemigroupCore.Create(dividedPrefix);
            if (!Contains(prefixSemigroup, target))
                return new(false,
                    $"Telescopic condition fails at i={i + 1}: {target} is not generated by the normalized prefix.",
                    WitnessValue: target,
                    WitnessIndex: i + 1);

            prefixGcd = currentGcd;
        }

        return new(true, "Telescopic: every normalized generator belongs to the semigroup generated by its normalized prefix.");
    }

    private static bool Contains(NumericalSemigroupCore s, long value)
    {
        if (value < 0)
            return false;

        var residue = (int)(value % s.Multiplicity);
        return value >= s.AperySet[residue];
    }

    private static long GreatestCommonDivisor(long left, long right)
    {
        while (right != 0)
        {
            var remainder = left % right;
            left = right;
            right = remainder;
        }

        return Math.Abs(left);
    }
}
