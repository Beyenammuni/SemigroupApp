namespace SemigroupApp.Application.Calculations.Engine;

/// <summary>
/// Enumerates numerical semigroups by genus using the effective-generator tree.
/// A child is S minus one effective minimal generator; its minimal generators
/// are recomputed from membership, rather than guessed from a generator formula.
/// </summary>
public static class SemigroupTreeEnumerator
{
    public static IEnumerable<NumericalSemigroupCore> EnumerateThroughGenus(
        int maximumGenus,
        CancellationToken cancellationToken = default)
    {
        if (maximumGenus < 0)
            throw new ArgumentOutOfRangeException(nameof(maximumGenus));

        var root = NumericalSemigroupCore.Create([1L]);
        var current = new List<NumericalSemigroupCore> { root };
        yield return root;

        for (var genus = 0; genus < maximumGenus; genus++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = new List<NumericalSemigroupCore>();
            var seen = new HashSet<string>(StringComparer.Ordinal);

            foreach (var parent in current)
            {
                cancellationToken.ThrowIfCancellationRequested();
                foreach (var effective in parent.MinimalGenerators.Where(x => x > parent.FrobeniusNumber))
                {
                    var child = RemoveEffectiveGenerator(parent, effective);
                    if (child.Genus != parent.Genus + 1)
                        throw new InvalidOperationException("Tree edge did not increase genus by exactly one.");

                    var key = SemigroupCatalogAuditor.CreateCanonicalGeneratorKey(child.MinimalGenerators);
                    if (seen.Add(key))
                        next.Add(child);
                }
            }

            next.Sort((a, b) => StringComparer.Ordinal.Compare(
                SemigroupCatalogAuditor.CreateCanonicalGeneratorKey(a.MinimalGenerators),
                SemigroupCatalogAuditor.CreateCanonicalGeneratorKey(b.MinimalGenerators)));

            foreach (var child in next)
                yield return child;

            current = next;
        }
    }

    private static NumericalSemigroupCore RemoveEffectiveGenerator(
        NumericalSemigroupCore parent, long removed)
    {
        if (!parent.MinimalGenerators.Contains(removed) || removed <= parent.FrobeniusNumber)
            throw new ArgumentException("The removed element must be an effective minimal generator.", nameof(removed));

        // Removing x changes the conductor to x+1. Every minimal generator of
        // the child is at most 2c-1, so it can be recovered by a finite scan.
        var childConductor = checked(removed + 1);
        var upper = checked(2 * childConductor - 1);
        if (upper > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(removed), "Child conductor is too large for finite generator recovery.");

        bool IsInParent(long n)
        {
            if (n == 0) return true;
            if (n > parent.FrobeniusNumber) return true;
            return parent.AperySet[(int)(n % parent.Multiplicity)] <= n;
        }

        bool IsInChild(long n) => n != removed && IsInParent(n);

        var generators = new List<long>();
        for (long n = 1; n <= upper; n++)
        {
            if (!IsInChild(n)) continue;

            var decomposable = false;
            for (long a = 1; a <= n / 2; a++)
            {
                if (IsInChild(a) && IsInChild(n - a))
                {
                    decomposable = true;
                    break;
                }
            }

            if (!decomposable)
                generators.Add(n);
        }

        return NumericalSemigroupCore.Create(generators);
    }
}
