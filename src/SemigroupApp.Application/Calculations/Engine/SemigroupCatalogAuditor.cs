namespace SemigroupApp.Application.Calculations.Engine;

/// <summary>
/// A compact row emitted by an independent semigroup-tree traversal.
/// The generator key must be canonical (strictly increasing, comma-separated).
/// </summary>
public sealed record SemigroupCatalogAuditRow(int Genus, string CanonicalGeneratorKey);

public sealed record SemigroupCatalogAuditResult(
    bool IsValid,
    long TotalRows,
    IReadOnlyDictionary<int, long> CountsByGenus,
    IReadOnlyList<string> Errors);

/// <summary>
/// Validates catalogue export integrity without trusting database row counts.
/// It checks genus bounds, canonical-key uniqueness, and the published genus-25
/// reference totals. It does not itself enumerate the semigroup tree.
/// </summary>
public static class SemigroupCatalogAuditor
{
    public const int TargetMaximumGenus = 25;
    public const long ExpectedCumulativeCountThrough25 = 1_179_597;
    public const long ExpectedGenus25Count = 467_224;

    public static SemigroupCatalogAuditResult Audit(
        IEnumerable<SemigroupCatalogAuditRow> rows,
        int maximumGenus = TargetMaximumGenus,
        bool requirePublishedGenus25Totals = false)
    {
        ArgumentNullException.ThrowIfNull(rows);
        if (maximumGenus < 0 || maximumGenus > TargetMaximumGenus)
            throw new ArgumentOutOfRangeException(nameof(maximumGenus));

        var counts = new Dictionary<int, long>();
        var keys = new HashSet<string>(StringComparer.Ordinal);
        var errors = new List<string>();
        long total = 0;

        foreach (var row in rows)
        {
            total = checked(total + 1);

            if (row is null)
            {
                errors.Add("Catalogue contains a null row.");
                continue;
            }

            if (row.Genus < 0 || row.Genus > maximumGenus)
                errors.Add($"Genus {row.Genus} is outside the requested range 0..{maximumGenus}.");

            if (string.IsNullOrWhiteSpace(row.CanonicalGeneratorKey))
                errors.Add("A catalogue row has an empty canonical generator key.");
            else if (!keys.Add(row.CanonicalGeneratorKey))
                errors.Add($"Duplicate semigroup key: {row.CanonicalGeneratorKey}.");

            counts[row.Genus] = counts.GetValueOrDefault(row.Genus) + 1;
        }

        if (requirePublishedGenus25Totals && maximumGenus == TargetMaximumGenus)
        {
            if (total != ExpectedCumulativeCountThrough25)
                errors.Add($"Expected {ExpectedCumulativeCountThrough25} rows through genus 25, found {total}.");

            var genus25 = counts.GetValueOrDefault(25);
            if (genus25 != ExpectedGenus25Count)
                errors.Add($"Expected {ExpectedGenus25Count} genus-25 rows, found {genus25}.");
        }

        return new SemigroupCatalogAuditResult(
            errors.Count == 0,
            total,
            new SortedDictionary<int, long>(counts),
            errors.AsReadOnly());
    }

    public static string CreateCanonicalGeneratorKey(IEnumerable<long> minimalGenerators)
    {
        ArgumentNullException.ThrowIfNull(minimalGenerators);
        var values = minimalGenerators.ToArray();

        if (values.Length == 0 || values.Any(x => x <= 0))
            throw new ArgumentException("A canonical key requires positive minimal generators.", nameof(minimalGenerators));

        if (!values.SequenceEqual(values.Order()) || values.Distinct().Count() != values.Length)
            throw new ArgumentException("Generators must be strictly increasing and distinct.", nameof(minimalGenerators));

        return string.Join(",", values);
    }
}
