using SemigroupApp.Application.Calculations.Engine;

namespace SemigroupApp.UnitTests.Calculations.Engine;

public sealed class SemigroupInvariantCalculatorTests
{
    [Fact]
    public void ThreeFive_HasExpectedGapsPseudoFrobeniusAndType()
    {
        var core = NumericalSemigroupCore.Create([3, 5]);
        var calculator = new SemigroupInvariantCalculator(core);

        Assert.Equal(new long[] { 1, 2, 4, 7 }, calculator.EnumerateGaps());
        Assert.Equal(new long[] { 7 }, calculator.GetPseudoFrobeniusNumbers());
        Assert.Equal(1, calculator.GetTypeValue());
        Assert.Equal(new long[] { 4, 7 }, calculator.EnumerateFundamentalGaps());
    }

    [Fact]
    public void SixTenFifteen_HasExpectedPseudoFrobeniusNumbersAndType()
    {
        var core = NumericalSemigroupCore.Create([6, 10, 15]);
        var calculator = new SemigroupInvariantCalculator(core);

        Assert.Equal(new long[] { 29, 19, 9 }, calculator.GetPseudoFrobeniusNumbers());
        Assert.Equal(3, calculator.GetTypeValue());
    }

    [Fact]
    public void Membership_UsesAperyCharacterization()
    {
        var calculator = new SemigroupInvariantCalculator(
            NumericalSemigroupCore.Create([3, 5]));

        Assert.True(calculator.Contains(0));
        Assert.True(calculator.Contains(3));
        Assert.True(calculator.Contains(5));
        Assert.True(calculator.Contains(8));
        Assert.False(calculator.Contains(1));
        Assert.False(calculator.Contains(7 + 0));
        Assert.False(calculator.Contains(-1));
    }

    [Fact]
    public void GapEnumeration_CanBeLimitedWithoutChangingOrdering()
    {
        var calculator = new SemigroupInvariantCalculator(
            NumericalSemigroupCore.Create([3, 5]));

        Assert.Equal(new long[] { 1, 2 }, calculator.EnumerateGaps(2));
    }

    [Fact]
    public void FundamentalGapEnumeration_CanBeLimited()
    {
        var calculator = new SemigroupInvariantCalculator(
            NumericalSemigroupCore.Create([3, 5]));

        Assert.Equal(new long[] { 4 }, calculator.EnumerateFundamentalGaps(1));
    }

    [Fact]
    public void UnitSemigroup_HasNoGapsOrPseudoFrobeniusNumbers()
    {
        var calculator = new SemigroupInvariantCalculator(
            NumericalSemigroupCore.Create([1]));

        Assert.Empty(calculator.EnumerateGaps());
        Assert.Empty(calculator.GetPseudoFrobeniusNumbers());
        Assert.Equal(0, calculator.GetTypeValue());
        Assert.Empty(calculator.EnumerateFundamentalGaps());
    }

    [Fact]
    public void NegativeEnumerationLimit_IsRejected()
    {
        var calculator = new SemigroupInvariantCalculator(
            NumericalSemigroupCore.Create([3, 5]));

        Assert.Throws<ArgumentOutOfRangeException>(() => calculator.EnumerateGaps(-1).ToArray());
        Assert.Throws<ArgumentOutOfRangeException>(() => calculator.EnumerateFundamentalGaps(-1).ToArray());
    }
}
