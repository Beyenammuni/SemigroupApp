namespace SemigroupApp.Application.Calculations.Engine;

/// <summary>
/// One gap's contribution to the D'Anna type-sequence filtration.
/// ThresholdIndex is 1-based and identifies the first s_i for which
/// gap + S_i is contained in S.
/// </summary>
public sealed record TypeSequenceGapTrace(
    long Gap,
    long LargestFailingSemigroupElement,
    long Threshold,
    int ThresholdIndex);

/// <summary>
/// The finite filtration S(0) subset S(1) subset ... subset S(n)=N,
/// where S_i={s in S | s>=s_i} and S(i)=S-S_i.
/// The i-th type value is |S(i)\S(i-1)|.
/// </summary>
public sealed record TypeSequenceResult(
    IReadOnlyList<int> Values,
    IReadOnlyList<long> Thresholds,
    IReadOnlyList<IReadOnlyList<long>> AddedGapsByStep,
    IReadOnlyList<TypeSequenceGapTrace> GapTraces,
    long GenusFromSequence)
{
    public bool GenusIdentityHolds(long genus) => GenusFromSequence == genus;
}

public static class TypeSequenceCalculator
{
    public static TypeSequenceResult Calculate(NumericalSemigroupCore semigroup)
    {
        ArgumentNullException.ThrowIfNull(semigroup);

        if (semigroup.Genus == 0)
        {
            return new TypeSequenceResult(
                Array.Empty<int>(),
                Array.Empty<long>(),
                Array.Empty<IReadOnlyList<long>>(),
                Array.Empty<TypeSequenceGapTrace>(),
                0);
        }

        var frobenius = semigroup.FrobeniusNumber;
        var leftElements = new List<long>();
        for (long value = 1; value <= frobenius; value++)
        {
            if (Contains(semigroup, value))
                leftElements.Add(value);
        }

        // n(S)=|S intersect {0,...,F}|. The thresholds are s_1,...,s_(n-1),c,
        // with s_0=0 and s_n=c=F+1.
        var thresholds = new List<long>(leftElements.Count + 1);
        thresholds.AddRange(leftElements);
        thresholds.Add(semigroup.Conductor);

        var addedByStep = Enumerable.Range(0, thresholds.Count)
            .Select(_ => new List<long>())
            .ToArray();
        var traces = new List<TypeSequenceGapTrace>(semigroup.Gaps.Count);

        foreach (var gap in semigroup.Gaps)
        {
            // S(i) contains gap iff gap+s belongs to S for every s in S_i.
            // Since every integer >F is in S, only s<=F-gap can fail.
            long largestFailingElement = 0;
            foreach (var element in leftElements)
            {
                if (element > frobenius - gap)
                    break;

                if (!Contains(semigroup, checked(gap + element)))
                    largestFailingElement = element;
            }

            var index = thresholds.BinarySearch(largestFailingElement + 1);
            if (index < 0)
                index = ~index;

            // Thresholds are strictly increasing and conductor is greater than F,
            // so every gap belongs to exactly one filtration difference.
            if (index >= thresholds.Count)
                throw new InvalidOperationException(
                    $"No filtration step contains gap {gap}; the type-sequence chain is incomplete.");

            addedByStep[index].Add(gap);
            traces.Add(new TypeSequenceGapTrace(
                gap,
                largestFailingElement,
                thresholds[index],
                index + 1));
        }

        var values = addedByStep.Select(gaps => gaps.Count).ToArray();
        var genusFromSequence = values.Aggregate(0L, (sum, value) => checked(sum + value));

        if (genusFromSequence != semigroup.Genus)
            throw new InvalidOperationException(
                $"D'Anna type-sequence identity failed: sum(t_i)={genusFromSequence}, genus={semigroup.Genus}.");

        if (values.Length > 0 && values[0] != semigroup.Type)
            throw new InvalidOperationException(
                $"The first type-sequence value {values[0]} differs from PF type {semigroup.Type}.");

        return new TypeSequenceResult(
            Array.AsReadOnly(values),
            Array.AsReadOnly(thresholds.ToArray()),
            Array.AsReadOnly(addedByStep
                .Select(step => (IReadOnlyList<long>)Array.AsReadOnly(step.ToArray()))
                .ToArray()),
            Array.AsReadOnly(traces.ToArray()),
            genusFromSequence);
    }

    private static bool Contains(NumericalSemigroupCore semigroup, long value)
    {
        if (value < 0)
            return false;

        var residue = (int)(value % semigroup.Multiplicity);
        return value >= semigroup.AperySet[residue];
    }
}
