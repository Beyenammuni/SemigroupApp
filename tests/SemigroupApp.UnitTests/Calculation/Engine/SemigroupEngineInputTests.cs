using SemigroupApp.Application.Calculations.Engine;

namespace SemigroupApp.UnitTests.Calculations.Engine;

public class SemigroupEngineInputTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void ParseGenerators_With_Empty_Input_Should_Return_Error(
    string input)
    {
        // Act
        var result = SemigroupEngine.ParseGenerators(input, out var error);

    // Assert
    Assert.Null(result);
        Assert.NotNull(error);
    }

    [Theory]
    [InlineData("3,a")]
    [InlineData("hello")]
    [InlineData("3,5,test")]
    public void ParseGenerators_With_Non_Integer_Value_Should_Return_Error(
        string input)
    {
        // Act
        var result = SemigroupEngine.ParseGenerators(input, out var error);

        // Assert
        Assert.Null(result);
        Assert.NotNull(error);
    }

    [Theory]
    [InlineData("0,5")]
    [InlineData("-3,5")]
    [InlineData("3,-5")]
    public void ParseGenerators_With_Non_Positive_Value_Should_Return_Error(
        string input)
    {
        // Act
        var result = SemigroupEngine.ParseGenerators(input, out var error);

        // Assert
        Assert.Null(result);
        Assert.NotNull(error);
    }

    [Fact]
    public void ParseGenerators_Should_Allow_Semicolon_Separated_Values()
    {
        // Act
        var result = SemigroupEngine.ParseGenerators("3;5;7", out var error);

        // Assert
        Assert.NotNull(result);
        Assert.Null(error);
        Assert.Equal(new[] { 3, 5, 7 }, result);
    }

    [Fact]
    public void ParseGenerators_Should_Allow_Space_Separated_Values()
    {
        // Act
        var result = SemigroupEngine.ParseGenerators("3 5 7", out var error);

        // Assert
        Assert.NotNull(result);
        Assert.Null(error);
        Assert.Equal(new[] { 3, 5, 7 }, result);
    }
}