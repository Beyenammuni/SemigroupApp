using SemigroupApp.Application.Calculations.Engine;

namespace SemigroupApp.UnitTests.Calculations.Engine;

public class SemigroupEngineCalculationTests
{
    [Fact]
    public void Generate_3_5_Should_Calculate_Core_Values()
    {
        // Arrange
        var engine = new SemigroupEngine();

    // Act
    engine.Generate([3, 5]);

        // Assert
        Assert.True(engine.IsGenerated);

        Assert.Equal(new[] { 3, 5 }, engine.Generators);
        Assert.Equal(2, engine.NumGenerators);

        Assert.Equal(9, engine.Limit);

        Assert.Equal(7, engine.FrobeniusNumber);

        Assert.Equal(4, engine.ElementCount);

        Assert.Equal(4, engine.GapCount);

        Assert.Equal(1, engine.FundamentalGapCount);

        Assert.Equal(4, engine.SmallElementCount);
    }

    [Fact]
    public void Generate_3_5_Should_Create_Correct_Semigroup()
    {
        // Arrange
        var engine = new SemigroupEngine();

        // Act
        engine.Generate([3, 5]);

        // Assert
        Assert.Equal(1, engine.S[0]);
        Assert.Equal(0, engine.S[1]);
        Assert.Equal(0, engine.S[2]);
        Assert.Equal(1, engine.S[3]);
        Assert.Equal(0, engine.S[4]);
        Assert.Equal(1, engine.S[5]);
        Assert.Equal(1, engine.S[6]);
        Assert.Equal(0, engine.S[7]);
        Assert.Equal(1, engine.S[8]);
    }

    [Fact]
    public void Generate_3_5_Should_Create_Correct_Holes()
    {
        // Arrange
        var engine = new SemigroupEngine();

        // Act
        engine.Generate([3, 5]);

        // Assert
        Assert.Equal(0, engine.Holes[0]);
        Assert.Equal(1, engine.Holes[1]);
        Assert.Equal(1, engine.Holes[2]);
        Assert.Equal(0, engine.Holes[3]);
        Assert.Equal(1, engine.Holes[4]);
        Assert.Equal(0, engine.Holes[5]);
        Assert.Equal(0, engine.Holes[6]);
        Assert.Equal(1, engine.Holes[7]);
        Assert.Equal(0, engine.Holes[8]);
    }

    [Fact]
    public void Generate_3_5_Should_Have_Correct_Generator_Text()
    {
        // Arrange
        var engine = new SemigroupEngine();

        // Act
        engine.Generate([3, 5]);

        // Assert
        Assert.Equal("3, 5", engine.GeneratorText);
    }

    [Fact]
    public void Generate_3_5_7_Should_Calculate_Core_Values()
    {
        // Arrange
        var engine = new SemigroupEngine();


    // Act
    engine.Generate([3, 5, 7]);

        // Assert
        Assert.True(engine.IsGenerated);

        Assert.Equal(new[] { 3, 5, 7 }, engine.Generators);
        Assert.Equal(3, engine.NumGenerators);

        Assert.Equal(13, engine.Limit);

        Assert.Equal(4, engine.FrobeniusNumber);

        Assert.Equal(2, engine.ElementCount);

        Assert.Equal(3, engine.GapCount);

        Assert.Equal(0, engine.FundamentalGapCount);

        Assert.Equal(2, engine.SmallElementCount);
    }

    [Fact]
    public void Generate_3_5_7_Should_Create_Correct_Semigroup()
    {
        // Arrange
        var engine = new SemigroupEngine();

        // Act
        engine.Generate([3, 5, 7]);

        // Assert
        Assert.Equal(1, engine.S[0]);
        Assert.Equal(0, engine.S[1]);
        Assert.Equal(0, engine.S[2]);
        Assert.Equal(1, engine.S[3]);
        Assert.Equal(0, engine.S[4]);
        Assert.Equal(1, engine.S[5]);
        Assert.Equal(1, engine.S[6]);
        Assert.Equal(1, engine.S[7]);
        Assert.Equal(1, engine.S[8]);
        Assert.Equal(1, engine.S[9]);
        Assert.Equal(1, engine.S[10]);
        Assert.Equal(1, engine.S[11]);
        Assert.Equal(1, engine.S[12]);
    }

    [Fact]
    public void Generate_3_5_7_Should_Create_Correct_Holes()
    {
        // Arrange
        var engine = new SemigroupEngine();

        // Act
        engine.Generate([3, 5, 7]);

        // Assert
        Assert.Equal(0, engine.Holes[0]);
        Assert.Equal(1, engine.Holes[1]);
        Assert.Equal(1, engine.Holes[2]);
        Assert.Equal(0, engine.Holes[3]);
        Assert.Equal(1, engine.Holes[4]);
        Assert.Equal(0, engine.Holes[5]);
        Assert.Equal(0, engine.Holes[6]);
        Assert.Equal(0, engine.Holes[7]);
    }

    [Fact]
    public void Generate_3_5_7_Should_Have_Correct_Generator_Text()
    {
        // Arrange
        var engine = new SemigroupEngine();

        // Act
        engine.Generate([3, 5, 7]);

        // Assert
        Assert.Equal("3, 5, 7", engine.GeneratorText);
    }

}

