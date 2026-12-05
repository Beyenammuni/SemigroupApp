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
