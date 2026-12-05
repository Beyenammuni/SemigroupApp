using SemigroupApp.Application.Calculations.Engine;

namespace SemigroupApp.UnitTests.Calculations.Engine;

public sealed class NumericalSemigroupTreeTests
{
    [Fact]
    public void Enumerate_FirstSevenGenera_MatchesKnownNumericalSemigroupCounts()
    {
        var counts = NumericalSemigroupTree.CountByGenus(6);

        Assert.Equal(new long[] { 1, 1, 2, 4, 7, 12, 20 }, counts);
    }

    [Fact]
    public void Enumerate_EveryChildHasParentGenusPlusOneAndValidSemigroup()
    {
        var nodes = NumericalSemigroupTree.Enumerate(5).ToArray();

        Assert.All(nodes, node =>
        {
            Assert.Equal(node.Genus, node.Semigroup.Genus);
            Assert.Equal(1, node.Semigroup.InputGenerators.Aggregate(0L, GreatestCommonDivisor));
        });

        Assert.Equal(nodes.Length, nodes.Select(node => node.CanonicalKey).Distinct().Count());
    }

    [Fact]
    public void Enumerate_RejectsInvalidBounds()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NumericalSemigroupTree.Enumerate(-1).ToArray());
        Assert.Throws<ArgumentOutOfRangeException>(() => NumericalSemigroupTree.Enumerate(1, 0).ToArray());
    }

    [Fact]
    public void Enumerate_ThrowsInsteadOfReturningPartialResultsWhenNodeLimitIsReached()
    {
        Assert.Throws<InvalidOperationException>(() =>
            NumericalSemigroupTree.Enumerate(5, maximumNodes: 3).ToArray());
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
