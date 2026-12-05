using SemigroupApp.Application.Calculations.Engine;

namespace SemigroupApp.UnitTests.Calculations.Engine;

public sealed class SemigroupTreeEnumeratorTests
{
    [Fact]
    public void EnumerateThroughGenus_ProducesKnownInitialTreeCounts()
    {
        var rows = SemigroupTreeEnumerator.EnumerateThroughGenus(3).ToArray();

        Assert.Equal(1, rows.Count(x => x.Genus == 0));
        Assert.Equal(1, rows.Count(x => x.Genus == 1));
        Assert.Equal(2, rows.Count(x => x.Genus == 2));
        Assert.Equal(4, rows.Count(x => x.Genus == 3));
        Assert.Equal(8, rows.Length);
    }

    [Fact]
    public void EnumerateThroughGenus_ProducesDistinctCanonicalSemigroups()
    {
        var rows = SemigroupTreeEnumerator.EnumerateThroughGenus(5).ToArray();

        var keys = rows.Select(x =>
            SemigroupCatalogAuditor.CreateCanonicalGeneratorKey(x.MinimalGenerators)).ToArray();

        Assert.Equal(keys.Length, keys.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void EnumerateThroughGenus_EveryChildAddsExactlyOneGap()
    {
        var rows = SemigroupTreeEnumerator.EnumerateThroughGenus(5).ToArray();

        Assert.All(rows.Where(x => x.Genus > 0), row =>
            Assert.Equal(row.Genus, row.Gaps.Count));
    }

    [Fact]
    public void EnumerateThroughGenus_RejectsNegativeMaximum()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            SemigroupTreeEnumerator.EnumerateThroughGenus(-1).ToArray());
    }

    [Fact]
    public void EnumerateThroughGenus_ObservesCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Assert.Throws<OperationCanceledException>(() =>
            SemigroupTreeEnumerator.EnumerateThroughGenus(5, cancellation.Token).ToArray());
    }
    [Fact]
    public void EnumerateThroughGenus_MatchesPublishedCountsThroughGenusEight()
    {
        var rows = SemigroupTreeEnumerator.EnumerateThroughGenus(8).ToArray();

        var expected = new long[] { 1, 1, 2, 4, 7, 12, 23, 39, 67 };
        for (var genus = 0; genus < expected.Length; genus++)
            Assert.Equal(expected[genus], rows.LongCount(x => x.Genus == genus));

        var keys = rows.Select(x =>
            SemigroupCatalogAuditor.CreateCanonicalGeneratorKey(x.MinimalGenerators)).ToArray();
        Assert.Equal(keys.Length, keys.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void EnumerateThroughGenus_EveryResultHasCoprimeMinimalGenerators()
    {
        var rows = SemigroupTreeEnumerator.EnumerateThroughGenus(8).ToArray();

        Assert.All(rows, row =>
        {
            Assert.NotEmpty(row.MinimalGenerators);
            Assert.Equal(1L, row.MinimalGenerators.Aggregate(0L, GreatestCommonDivisor));
        });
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
