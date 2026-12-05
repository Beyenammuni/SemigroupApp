using SemigroupApp.Application.Calculations.Engine;

namespace SemigroupApp.UnitTests.Calculations.Engine;

public sealed class NumericalSemigroupCoreTests
{
    [Fact]
    public void Create_ThreeFive_ComputesAperyAndInvariants()
    {
        var core = NumericalSemigroupCore.Create([3, 5]);

        Assert.Equal(new long[] { 3, 5 }, core.InputGenerators);
        Assert.Equal(new long[] { 3, 5 }, core.MinimalGenerators);
        Assert.Equal(new long[] { 0, 10, 5 }, core.AperySet);
        Assert.Equal(3, core.Multiplicity);
        Assert.Equal(7, core.FrobeniusNumber);
        Assert.Equal(8, core.Conductor);
        Assert.Equal(4, core.Genus);
    }

    [Fact]
    public void Create_IsIndependentOfInputOrder()
    {
        var first = NumericalSemigroupCore.Create([3, 5, 7]);
        var second = NumericalSemigroupCore.Create([7, 5, 3]);

        Assert.Equal(first.InputGenerators, second.InputGenerators);
        Assert.Equal(first.MinimalGenerators, second.MinimalGenerators);
        Assert.Equal(first.AperySet, second.AperySet);
        Assert.Equal(first.FrobeniusNumber, second.FrobeniusNumber);
        Assert.Equal(first.Genus, second.Genus);
    }

    [Fact]
    public void Create_RemovesDuplicateGenerators()
    {
        var core = NumericalSemigroupCore.Create([3, 3, 5, 5]);

        Assert.Equal(new long[] { 3, 5 }, core.InputGenerators);
        Assert.Equal(new long[] { 3, 5 }, core.MinimalGenerators);
    }

    [Fact]
    public void Create_RemovesRedundantGenerator()
    {
        // 8 = 3 + 5, so it is not a minimal generator.
        var core = NumericalSemigroupCore.Create([3, 5, 8]);

        Assert.Equal(new long[] { 3, 5, 8 }, core.InputGenerators);
        Assert.Equal(new long[] { 3, 5 }, core.MinimalGenerators);
        Assert.Equal(new long[] { 0, 10, 5 }, core.AperySet);
    }

    [Fact]
    public void Create_DoesNotTreatSevenAsRedundantInThreeFiveSeven()
    {
        // 7 cannot be written as a nonnegative combination of 3 and 5.
        var core = NumericalSemigroupCore.Create([3, 5, 7]);

        Assert.Equal(new long[] { 3, 5, 7 }, core.MinimalGenerators);
        Assert.Equal(new long[] { 0, 7, 5 }, core.AperySet);
        Assert.Equal(4, core.FrobeniusNumber);
        Assert.Equal(3, core.Genus);
    }

    [Fact]
    public void Create_AcceptsCollectiveGcdOneEvenWhenEveryPairHasNontrivialGcd()
    {
        var core = NumericalSemigroupCore.Create([6, 10, 15]);

        Assert.Equal(new long[] { 6, 10, 15 }, core.MinimalGenerators);
        Assert.Equal(new long[] { 0, 25, 20, 15, 10, 35 }, core.AperySet);
        Assert.Equal(29, core.FrobeniusNumber);
        Assert.Equal(30, core.Conductor);
        Assert.Equal(15, core.Genus);
    }

    [Fact]
    public void Create_ThreeFive_ComputesGapsPseudoFrobeniusAndFundamentalGaps()
    {
        var core = NumericalSemigroupCore.Create([3, 5]);

        Assert.Equal(new long[] { 1, 2, 4, 7 }, core.Gaps);
        Assert.Equal(new long[] { 7 }, core.PseudoFrobeniusNumbers);
        Assert.Equal(new long[] { 4, 7 }, core.FundamentalGaps);
        Assert.Equal(1, core.Type);
    }

    [Fact]
    public void Create_FundamentalGapsMatchNumericalSgpsReferenceExample()
    {
        var core = NumericalSemigroupCore.Create([5, 7, 11]);

        Assert.Equal(
            new long[] { 1, 2, 3, 4, 6, 8, 9, 13 },
            core.Gaps);
        Assert.Equal(
            new long[] { 6, 8, 9, 13 },
            core.FundamentalGaps);
    }

    [Fact]
    public void Create_UnitGeneratorHasNoGapsOrPseudoFrobeniusNumbers()
    {
        var core = NumericalSemigroupCore.Create([1, 3, 5]);

        Assert.Empty(core.Gaps);
        Assert.Empty(core.PseudoFrobeniusNumbers);
        Assert.Empty(core.FundamentalGaps);
        Assert.Equal(0, core.Type);
    }

    [Fact]
    public void Create_RejectsGeneratorSetWithGcdGreaterThanOne()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => NumericalSemigroupCore.Create([4, 6]));

        Assert.Contains("gcd", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Create_UnitGeneratorProducesAllNonnegativeIntegers()
    {
        var core = NumericalSemigroupCore.Create([1, 3, 5]);

        Assert.Equal(new long[] { 1 }, core.MinimalGenerators);
        Assert.Equal(new long[] { 0 }, core.AperySet);
        Assert.Equal(-1, core.FrobeniusNumber);
        Assert.Equal(0, core.Conductor);
        Assert.Equal(0, core.Genus);
    }

    [Fact]
    public void GetAperyElement_RejectsResidueOutsideRange()
    {
        var core = NumericalSemigroupCore.Create([3, 5]);

        Assert.Throws<ArgumentOutOfRangeException>(() => core.GetAperyElement(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => core.GetAperyElement(3));
    }

    [Fact]
    public void Create_RejectsNonPositiveGenerators()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => NumericalSemigroupCore.Create([3, 0, 5]));
    }

    [Fact]
    public void Create_RejectsEmptyGeneratorSet()
    {
        Assert.Throws<ArgumentException>(
            () => NumericalSemigroupCore.Create(Array.Empty<long>()));
    }
    [Fact]
    public void Create_AperyAndGenusMatchIndependentDynamicProgrammingOracle()
    {
        long[][] samples =
        [
            [4, 7, 9],
            [5, 6, 13],
            [6, 9, 20],
            [7, 10, 12, 15],
            [8, 9, 11],
            [9, 10, 11, 13],
            [10, 13, 17, 19],
            [11, 14, 17, 23]
        ];

        foreach (var generators in samples)
        {
            var core = NumericalSemigroupCore.Create(generators);
            var expectedApery = BuildAperyByDynamicProgramming(generators, core.Multiplicity,
                core.AperySet.Max());

            Assert.Equal(expectedApery, core.AperySet);

            var expectedGenus = Enumerable.Range(0, checked((int)core.FrobeniusNumber + 1))
                .LongCount(value => !IsRepresentable(value, generators));

            Assert.Equal(expectedGenus, core.Genus);
        }
    }

    private static long[] BuildAperyByDynamicProgramming(
        IReadOnlyList<long> generators,
        long multiplicity,
        long maximum)
    {
        var reachable = new bool[checked((int)maximum + 1)];
        reachable[0] = true;

        for (var value = 0; value < reachable.Length; value++)
        {
            if (!reachable[value])
                continue;

            foreach (var generator in generators)
            {
                var next = value + generator;
                if (next < reachable.Length)
                    reachable[(int)next] = true;
            }
        }

        var apery = Enumerable.Repeat(long.MaxValue, checked((int)multiplicity)).ToArray();
        for (var value = 0; value < reachable.Length; value++)
        {
            if (reachable[value])
            {
                var residue = (int)(value % multiplicity);
                apery[residue] = Math.Min(apery[residue], value);
            }
        }

        return apery;
    }

    private static bool IsRepresentable(long value, IReadOnlyList<long> generators)
    {
        if (value < 0)
            return false;

        var reachable = new bool[checked((int)value + 1)];
        reachable[0] = true;

        for (var current = 0; current <= value; current++)
        {
            if (!reachable[(int)current])
                continue;

            foreach (var generator in generators)
            {
                var next = current + generator;
                if (next <= value)
                    reachable[(int)next] = true;
            }
        }

        return reachable[(int)value];
    }

}
