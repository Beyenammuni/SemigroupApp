using SemigroupApp.Application.Calculations.Engine;

namespace SemigroupApp.UnitTests.Calculations.Engine;

public sealed class NumericalSemigroupClassificationTests
{
    [Fact]
    public void Classify_TwoThree_ProducesExpectedSevenDecisions()
    {
        var result = NumericalSemigroupCore.Create([2, 3]).Classifications;

        Assert.True(result.Symmetric.IsMember);
        Assert.False(result.PseudoSymmetric.IsMember);
        Assert.True(result.Med.IsMember);
        Assert.True(result.Arf.IsMember);
        Assert.True(result.Saturated.IsMember);
        Assert.False(result.Perfect.IsMember);
        Assert.True(result.Telescopic.IsMember);
        Assert.NotNull(result.Perfect.WitnessValue);
    }

    [Fact]
    public void Classify_ThreeFourFive_IsPseudoSymmetricAndProvidesMidpointWitness()
    {
        var result = NumericalSemigroupCore.Create([3, 4, 5]).Classifications;

        Assert.False(result.Symmetric.IsMember);
        Assert.True(result.PseudoSymmetric.IsMember);
        Assert.Contains("F/2=1", result.PseudoSymmetric.Explanation);
    }

    [Fact]
    public void Classify_ThreeFive_ProvidesArfSaturatedAndPerfectCounterexamples()
    {
        var result = NumericalSemigroupCore.Create([3, 5]).Classifications;

        Assert.False(result.Arf.IsMember);
        Assert.Equal(7, result.Arf.WitnessValue);
        Assert.Equal(5, result.Arf.WitnessX);
        Assert.Equal(3, result.Arf.WitnessY);
        Assert.False(result.Saturated.IsMember);
        Assert.Equal(6, result.Saturated.WitnessValue);
        Assert.Equal(7, result.Saturated.WitnessRequiredValue);
        Assert.False(result.Perfect.IsMember);
        Assert.Equal(4, result.Perfect.WitnessValue);
        Assert.True(result.Telescopic.IsMember);
    }

    [Fact]
    public void Classify_MedIsExactlyEmbeddingDimensionEqualsMultiplicity()
    {
        Assert.True(NumericalSemigroupCore.Create([3, 4, 5]).Classifications.Med.IsMember);
        Assert.False(NumericalSemigroupCore.Create([3, 5]).Classifications.Med.IsMember);
    }

    [Fact]
    public void Classify_SaturatedImpliesArfAndMedForTestedSmallSemigroups()
    {
        long[][] samples =
        [
            [2, 3],
            [3, 4, 5],
            [4, 5, 6, 7],
            [5, 6, 7, 8, 9]
        ];

        foreach (var generators in samples)
        {
            var result = NumericalSemigroupCore.Create(generators).Classifications;
            if (result.Saturated.IsMember)
            {
                Assert.True(result.Arf.IsMember);
                Assert.True(result.Med.IsMember);
            }
        }
    }
}
