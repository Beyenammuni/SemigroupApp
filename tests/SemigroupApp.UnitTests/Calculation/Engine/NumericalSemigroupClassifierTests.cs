using SemigroupApp.Application.Calculations.Engine;

namespace SemigroupApp.UnitTests.Calculations.Engine;

public sealed class NumericalSemigroupClassifierTests
{
    [Fact]
    public void Classify_ThreeFive_ReturnsExpectedDecisionsAndCounterexamples()
    {
        var result = NumericalSemigroupCore.Create([3, 5]).Classifications;

        Assert.True(result.Symmetric.IsMember);
        Assert.False(result.PseudoSymmetric.IsMember);
        Assert.False(result.Med.IsMember);
        Assert.False(result.Arf.IsMember);
        Assert.Equal(5, result.Arf.WitnessX);
        Assert.Equal(3, result.Arf.WitnessY);
        Assert.False(result.Saturated.IsMember);
        Assert.False(result.Perfect.IsMember);
        Assert.Contains(4, new[] { result.Perfect.WitnessValue, 7 });
        Assert.True(result.Telescopic.IsMember);
    }

    [Fact]
    public void Classify_ThreeFourFive_RecognizesPseudoSymmetricMedArfSaturatedAndPerfect()
    {
        var result = NumericalSemigroupCore.Create([3, 4, 5]).Classifications;

        Assert.False(result.Symmetric.IsMember);
        Assert.True(result.PseudoSymmetric.IsMember);
        Assert.True(result.Med.IsMember);
        Assert.True(result.Arf.IsMember);
        Assert.True(result.Saturated.IsMember);
        Assert.True(result.Perfect.IsMember);
        Assert.False(result.Telescopic.IsMember);
        Assert.Equal(2, NumericalSemigroupCore.Create([3, 4, 5]).FrobeniusNumber);
    }

    [Fact]
    public void Classify_UnitSemigroup_IsSymmetricMedArfSaturatedPerfectAndTelescopicButNotPseudoSymmetric()
    {
        var result = NumericalSemigroupCore.Create([1]).Classifications;

        Assert.True(result.Symmetric.IsMember);
        Assert.False(result.PseudoSymmetric.IsMember);
        Assert.True(result.Med.IsMember);
        Assert.True(result.Arf.IsMember);
        Assert.True(result.Saturated.IsMember);
        Assert.True(result.Perfect.IsMember);
        Assert.True(result.Telescopic.IsMember);
    }
}
