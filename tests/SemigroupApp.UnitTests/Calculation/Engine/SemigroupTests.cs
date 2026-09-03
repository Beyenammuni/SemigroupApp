using SemigroupApp.Application.Calculations.Engine;

namespace SemigroupApp.UnitTests.Calculations.Engine;

public class SemigroupEngineTests
{
    public static IEnumerable<object[]> ValidGeneratorInputs =>
    [
        ["3,5", new[] { 3, 5 }],
        ["3,5,7", new[] { 3, 5, 7 }]
    ];

    [Theory]
    [MemberData(nameof(ValidGeneratorInputs))]
    public void ParseGenerators_Should_Parse_Valid_Generators(
        string input,
        int[] expected)
    {
        // Act
        var result = SemigroupEngine.ParseGenerators(input, out var error);

        // Assert
        Assert.NotNull(result);
        Assert.Null(error);
        Assert.Equal(expected, result);
    }
    [Fact]
    public void Generate_With_3_5_Should_Create_Valid_Semigroup()
    {
        // Arrange
        var engine = new SemigroupEngine();

        // Act
        engine.Generate([3, 5]);

        // Assert
        Assert.True(engine.IsGenerated);
        Assert.Equal(2, engine.NumGenerators);
        Assert.Equal(new[] { 3, 5 }, engine.Generators);
    }
    [Fact]
    public void Generate_With_3_5_7_Should_Create_Valid_Semigroup()
    {
        // Arrange
        var engine = new SemigroupEngine();

        // Act
        engine.Generate([3, 5, 7]);

        // Assert
        Assert.True(engine.IsGenerated);
        Assert.Equal(3, engine.NumGenerators);
        Assert.Equal(new[] { 3, 5, 7 }, engine.Generators);
    }
    [Fact]
    public void Generate_With_3_5_7_Should_Calculate_Frobenius_Number()
    {
        // Arrange
        var engine = new SemigroupEngine();

        // Act
        engine.Generate([3, 5, 7]);

        // Assert
        Assert.Equal(4, engine.FrobeniusNumber);
    }
    [Fact]
    public void Generate_With_3_5_Should_Calculate_Correct_Summary()
    {
        // Arrange
        var engine = new SemigroupEngine();

        // Act
        engine.Generate([3, 5]);

        // Assert
        Assert.Equal(7, engine.FrobeniusNumber);
        Assert.Equal(4, engine.GapCount);
    }
    [Fact]
    public void Generate_With_3_5_7_Should_Calculate_Correct_Summary()
    {
        // Arrange
        var engine = new SemigroupEngine();

        // Act
        engine.Generate([3, 5, 7]);

        // Assert
        Assert.Equal(4, engine.FrobeniusNumber);
        Assert.Equal(3, engine.GapCount);
    }

}