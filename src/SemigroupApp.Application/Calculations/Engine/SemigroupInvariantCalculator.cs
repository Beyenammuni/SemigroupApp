namespace SemigroupApp.Application.Calculations.Engine;

/// <summary>
/// Exact invariants derived from the Apéry set of a numerical semigroup.
/// Gap collections are exposed as lazy sequences to avoid allocating Genus items eagerly.
/// </summary>
public sealed class SemigroupInvariantCalculator
{
    private readonly IReadOnlyList<long> _apery;
    private readonly IReadOnlyList<long> _minimalGenerators;
    private readonly long _multiplicity;
    private readonly long _frobenius;

    public SemigroupInvariantCalculator(NumericalSemigroupCore semigroup)
    {
        ArgumentNullException.ThrowIfNull(semigroup);
        _apery = semigroup.AperySet;
        _minimalGenerators = semigroup.MinimalGenerators;
        _multiplicity = semigroup.Multiplicity;
        _frobenius = semigroup.FrobeniusNumber;
    }

    /// <summary>
    /// Pseudo-Frobenius numbers are x outside S such that x+s belongs to S
    /// for every nonzero s in S. It is sufficient to test the minimal generators.
    ///
    /// Equivalently, PF(S) = { w-m | w is maximal in Ap(S,m) under <=_S }.
    /// </summary>
    public IReadOnlyList<long> GetPseudoFrobeniusNumbers()
    {
        var result = new List<long>();

        for (var i = 0; i < _apery.Count; i++)
        {
            var candidate = _apery[i];
            var isMaximal = true;

            for (var j = 0; j < _apery.Count; j++)
            {
                if (i == j)
                    continue;

                var difference = _apery[j] - candidate;
                if (difference > 0 && Contains(difference))
                {
                    isMaximal = false;
                    break;
                }
            }

            if (isMaximal && candidate >= _multiplicity)
                result.Add(checked(candidate - _multiplicity));
        }

        result.Sort();
        return result.AsReadOnly();
    }

    /// <summary>The type of S is the cardinality of its pseudo-Frobenius set.</summary>
    public int GetTypeValue() => GetPseudoFrobeniusNumbers().Count;

    /// <summary>
    /// Enumerates all gaps in increasing order. The optional maximumCount bounds
    /// output size; it does not change the mathematical definition of the gap set.
    /// </summary>
    public IEnumerable<long> EnumerateGaps(long? maximumCount = null)
    {
        if (maximumCount is < 0)
            throw new ArgumentOutOfRangeException(nameof(maximumCount));

        long emitted = 0;
        for (long value = 1; value <= _frobenius; value++)
        {
            if (Contains(value))
                continue;

            if (maximumCount.HasValue && emitted >= maximumCount.Value)
                yield break;

            emitted++;
            yield return value;
        }
    }

    /// <summary>
    /// Fundamental gaps are gaps x for which both 2x and 3x belong to S.
    /// This is the explicit 2x, 3x criterion used by this project.
    /// </summary>
    public IEnumerable<long> EnumerateFundamentalGaps(long? maximumCount = null)
    {
        if (maximumCount is < 0)
            throw new ArgumentOutOfRangeException(nameof(maximumCount));

        long emitted = 0;
        foreach (var gap in EnumerateGaps())
        {
            var twice = checked(gap * 2);
            var thrice = checked(gap * 3);

            if (!Contains(twice) || !Contains(thrice))
                continue;

            if (maximumCount.HasValue && emitted >= maximumCount.Value)
                yield break;

            emitted++;
            yield return gap;
        }
    }

    /// <summary>Membership test using the Apéry characterization.</summary>
    public bool Contains(long value)
    {
        if (value < 0)
            return false;

        var residue = (int)(value % _multiplicity);
        return value >= _apery[residue];
    }
}
