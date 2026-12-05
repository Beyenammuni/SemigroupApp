namespace SemigroupApp.Application.Calculations.Engine;

/// <summary>
/// Computes Apéry data and the minimal generating set using the
/// Böcker-Lipták Round Robin residue-table algorithm.
/// </summary>
internal static class AperySetCalculator
{
    internal sealed record Result(long[] Elements, long[] MinimalGenerators);

    /// <param name="sortedDistinctGenerators">
    /// Positive, strictly increasing generators whose gcd is one.
    /// </param>
    internal static Result Calculate(IReadOnlyList<long> sortedDistinctGenerators)
    {
        ArgumentNullException.ThrowIfNull(sortedDistinctGenerators);

        if (sortedDistinctGenerators.Count == 0)
            throw new ArgumentException("At least one generator is required.", nameof(sortedDistinctGenerators));

        var multiplicity = sortedDistinctGenerators[0];
        if (multiplicity <= 0 || multiplicity > Array.MaxLength)
            throw new ArgumentOutOfRangeException(nameof(sortedDistinctGenerators));

        var table = new long[(int)multiplicity];
        Array.Fill(table, long.MaxValue);
        table[0] = 0;

        var minimal = new List<long> { multiplicity };

        for (var index = 1; index < sortedDistinctGenerators.Count; index++)
        {
            var generator = sortedDistinctGenerators[index];
            var residue = (int)(generator % multiplicity);

            // The current table contains the least representable value in every
            // residue class reachable using the already accepted generators.
            if (table[residue] <= generator)
                continue;

            UpdateRoundRobin(table, multiplicity, generator);
            minimal.Add(generator);
        }

        if (table.Any(value => value == long.MaxValue))
            throw new InvalidOperationException(
                "The Round Robin table is incomplete although the generator gcd is one.");

        return new Result(table, minimal.ToArray());
    }

    private static void UpdateRoundRobin(long[] table, long multiplicity, long generator)
    {
        var divisor = GreatestCommonDivisor(multiplicity, generator);
        var cycleLength = multiplicity / divisor;

        for (long residueClass = 0; residueClass < divisor; residueClass++)
        {
            var current = long.MaxValue;

            for (long residue = residueClass; residue < multiplicity; residue += divisor)
                current = Math.Min(current, table[(int)residue]);

            if (current == long.MaxValue)
                continue;

            for (long step = 0; step < cycleLength - 1; step++)
            {
                current = checked(current + generator);
                var target = (int)(current % multiplicity);
                current = Math.Min(current, table[target]);
                table[target] = current;
            }
        }
    }

    private static long GreatestCommonDivisor(long left, long right)
    {
        while (right != 0)
        {
            var remainder = left % right;
            left = right;
            right = remainder;
        }

        return Math.Abs(left);
    }
}
