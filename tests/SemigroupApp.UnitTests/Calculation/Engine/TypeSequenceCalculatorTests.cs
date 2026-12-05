using SemigroupApp.Application.Calculations.Engine;

namespace SemigroupApp.UnitTests.Calculations.Engine;

public sealed class TypeSequenceCalculatorTests
{
    [Fact]
    public void Calculate_SymmetricSemigroup_HasAllOnes()
    {
        var semigroup = NumericalSemigroupCore.Create([4, 6, 11]);

        var result = TypeSequenceCalculator.Calculate(semigroup);

        Assert.Equal(new[] { 1, 1, 1, 1, 1, 1, 1 }, result.Values);
        Assert.Equal(semigroup.Genus, result.GenusFromSequence);
        Assert.Equal(semigroup.Type, result.Values[0]);
    }

    [Fact]
    public void Calculate_ExampleFromTypeSequenceLiterature_MatchesPublishedSequence()
    {
        var semigroup = NumericalSemigroupCore.Create([5, 7, 9]);

        var result = TypeSequenceCalculator.Calculate(semigroup);

        Assert.Equal(new[] { 2, 1, 1, 2, 1, 1 }, result.Values);
        Assert.Equal(8, semigroup.Genus);
        Assert.Equal(8, result.GenusFromSequence);
    }

    [Fact]
    public void Calculate_LiteratureExample_UsesLeftElementIndexIncludingZero()
    {
        var semigroup = NumericalSemigroupCore.Create([5, 7, 9]);

        var result = TypeSequenceCalculator.Calculate(semigroup);
        var sigmaByGap = result.GapTraces.ToDictionary(x => x.Gap, x => x.ThresholdIndex);

        // The published example lists left elements 0,5,7,9,10,12 and
        // sigma(13,11,8,6,4,3,2,1) = (1,1,2,3,4,5,4,6).
        Assert.Equal(1, sigmaByGap[13]);
        Assert.Equal(1, sigmaByGap[11]);
        Assert.Equal(2, sigmaByGap[8]);
        Assert.Equal(3, sigmaByGap[6]);
        Assert.Equal(4, sigmaByGap[4]);
        Assert.Equal(5, sigmaByGap[3]);
        Assert.Equal(4, sigmaByGap[2]);
        Assert.Equal(6, sigmaByGap[1]);
    }

    [Fact]
    public void Calculate_NaturalNumbers_HasEmptySequence()
    {
        var semigroup = NumericalSemigroupCore.Create([1]);

        var result = TypeSequenceCalculator.Calculate(semigroup);

        Assert.Empty(result.Values);
        Assert.Empty(result.Thresholds);
        Assert.Equal(0, result.GenusFromSequence);
    }

    [Fact]
    public void Calculate_EachGapAppearsInExactlyOneFiltrationDifference()
    {
        var semigroup = NumericalSemigroupCore.Create([6, 9, 20]);

        var result = TypeSequenceCalculator.Calculate(semigroup);
        var added = result.AddedGapsByStep.SelectMany(step => step).Order().ToArray();

        Assert.Equal(semigroup.Gaps.Order(), added);
        Assert.Equal(semigroup.Gaps.Count, result.GapTraces.Count);
        Assert.All(result.GapTraces, trace =>
        {
            Assert.InRange(trace.ThresholdIndex, 1, result.Values.Count);
            Assert.True(trace.Threshold > trace.LargestFailingSemigroupElement);
        });
    }

    [Fact]
    public void Calculate_IsInvariantUnderGeneratorPermutationAndDuplicates()
    {
        var first = TypeSequenceCalculator.Calculate(NumericalSemigroupCore.Create([5, 7, 9]));
        var second = TypeSequenceCalculator.Calculate(NumericalSemigroupCore.Create([9, 5, 7, 5]));

        Assert.Equal(first.Values, second.Values);
        Assert.Equal(first.Thresholds, second.Thresholds);
    }
}
