using SemigroupApp.Application.Calculations.Engine;

namespace SemigroupApp.UnitTests.Calculations.Engine;

public sealed class SemigroupCatalogAuditorTests
{
    [Fact]
    public void Audit_AcceptsUniqueCanonicalRowsWithinGenusBound()
    {
        var result = SemigroupCatalogAuditor.Audit(
        [
            new(0, "1"),
            new(1, "2,3"),
            new(2, "3,4")
        ], maximumGenus: 2);

        Assert.True(result.IsValid);
        Assert.Equal(3, result.TotalRows);
        Assert.Equal(1, result.CountsByGenus[0]);
        Assert.Equal(1, result.CountsByGenus[1]);
        Assert.Equal(1, result.CountsByGenus[2]);
    }

    [Fact]
    public void Audit_RejectsDuplicateSemigroupKeys()
    {
        var result = SemigroupCatalogAuditor.Audit(
        [
            new(1, "2,3"),
            new(2, "2,3")
        ], maximumGenus: 2);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.Contains("Duplicate"));
    }

    [Fact]
    public void Audit_RejectsOutOfRangeGenus()
    {
        var result = SemigroupCatalogAuditor.Audit(
            [new(3, "2,3")], maximumGenus: 2);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.Contains("outside"));
    }

    [Fact]
    public void Audit_RejectsIncorrectPublishedReferenceTotals()
    {
        var result = SemigroupCatalogAuditor.Audit(
            [new(25, "26,27")],
            maximumGenus: 25,
            requirePublishedGenus25Totals: true);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, x => x.Contains(SemigroupCatalogAuditor.ExpectedCumulativeCountThrough25.ToString()));
        Assert.Contains(result.Errors, x => x.Contains(SemigroupCatalogAuditor.ExpectedGenus25Count.ToString()));
    }

    [Fact]
    public void CreateCanonicalGeneratorKey_RequiresSortedDistinctPositiveValues()
    {
        Assert.Equal("3,5,8", SemigroupCatalogAuditor.CreateCanonicalGeneratorKey([3, 5, 8]));
        Assert.Throws<ArgumentException>(() => SemigroupCatalogAuditor.CreateCanonicalGeneratorKey([5, 3]));
        Assert.Throws<ArgumentException>(() => SemigroupCatalogAuditor.CreateCanonicalGeneratorKey([3, 3, 5]));
        Assert.Throws<ArgumentException>(() => SemigroupCatalogAuditor.CreateCanonicalGeneratorKey([0, 3]));
    }
}
