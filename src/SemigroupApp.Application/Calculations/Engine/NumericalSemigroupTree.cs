namespace SemigroupApp.Application.Calculations.Engine;

/// <summary>
/// Enumerates numerical semigroups by the classical semigroup tree.
/// A child is obtained by deleting an effective generator x (x &gt; F)
/// and adjoining F+x. The root N is handled separately.
/// </summary>
public static class NumericalSemigroupTree
{
    public sealed record Node(
        int Genus,
        NumericalSemigroupCore Semigroup,
        string CanonicalKey);

    /// <summary>
    /// Enumerates every vertex from genus zero through <paramref name="maximumGenus"/>.
    /// The node limit is a safety guard: if reached, enumeration fails explicitly
    /// rather than returning a silently incomplete catalogue.
    /// </summary>
    public static IEnumerable<Node> Enumerate(
        int maximumGenus,
        long maximumNodes = long.MaxValue,
        CancellationToken cancellationToken = default)
    {
        if (maximumGenus < 0)
            throw new ArgumentOutOfRangeException(nameof(maximumGenus));
        if (maximumNodes <= 0)
            throw new ArgumentOutOfRangeException(nameof(maximumNodes));

        var root = NumericalSemigroupCore.Create([1L]);
        var frontier = new List<Node>
        {
            new(0, root, "1")
        };
        long emitted = 0;

        while (frontier.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var next = new List<Node>();

            foreach (var node in frontier)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (++emitted > maximumNodes)
                    throw new InvalidOperationException(
                        $"Semigroup-tree node limit ({maximumNodes}) was reached. Results are incomplete.");

                yield return node;

                if (node.Genus >= maximumGenus)
                    continue;

                if (node.Genus == 0)
                {
                    var firstChild = NumericalSemigroupCore.Create([2L, 3L]);
                    next.Add(new Node(1, firstChild, "2,3"));
                    continue;
                }

                var frobenius = node.Semigroup.FrobeniusNumber;
                foreach (var effectiveGenerator in node.Semigroup.MinimalGenerators
                             .Where(generator => generator > frobenius))
                {
                    var childGenerators = node.Semigroup.MinimalGenerators
                        .Where(generator => generator != effectiveGenerator)
                        .Append(checked(frobenius + effectiveGenerator))
                        .Order()
                        .ToArray();

                    var child = NumericalSemigroupCore.Create(childGenerators);
                    var key = string.Join(",", child.MinimalGenerators);
                    next.Add(new Node(checked(node.Genus + 1), child, key));
                }
            }

            // A numerical semigroup has a unique parent in this tree. The guard
            // detects implementation errors instead of silently double-counting.
            var duplicate = next.GroupBy(node => node.CanonicalKey, StringComparer.Ordinal)
                .FirstOrDefault(group => group.Count() > 1);
            if (duplicate is not null)
                throw new InvalidOperationException(
                    $"Duplicate semigroup-tree child detected: {duplicate.Key}");

            frontier = next;
        }
    }

    /// <summary>Returns the number of semigroups at each genus in the generated range.</summary>
    public static IReadOnlyList<long> CountByGenus(
        int maximumGenus,
        long maximumNodes = long.MaxValue,
        CancellationToken cancellationToken = default)
    {
        var counts = new long[checked(maximumGenus + 1)];
        foreach (var node in Enumerate(maximumGenus, maximumNodes, cancellationToken))
            counts[node.Genus] = checked(counts[node.Genus] + 1);
        return Array.AsReadOnly(counts);
    }
}
