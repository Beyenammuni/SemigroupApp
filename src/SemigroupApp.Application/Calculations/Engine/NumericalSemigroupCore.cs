using System.Collections.ObjectModel;

namespace SemigroupApp.Application.Calculations.Engine;

/// <summary>
/// Immutable mathematical representation of a numerical semigroup.
/// The residue table is computed by <see cref="AperySetCalculator"/>.
/// </summary>
public sealed class NumericalSemigroupCore
{
    private readonly ReadOnlyCollection<long> _inputGenerators;
    private readonly ReadOnlyCollection<long> _minimalGenerators;
    private readonly ReadOnlyCollection<long> _aperySet;
    private readonly ReadOnlyCollection<long> _gaps;
    private readonly ReadOnlyCollection<long> _pseudoFrobeniusNumbers;
    private readonly ReadOnlyCollection<long> _fundamentalGaps;

    private NumericalSemigroupCore(
        long[] inputGenerators,
        long[] minimalGenerators,
        long[] aperySet,
        long[] gaps,
        long[] pseudoFrobeniusNumbers,
        long[] fundamentalGaps,
        long multiplicity,
        long frobeniusNumber,
        long conductor,
        long genus)
    {
        _inputGenerators = Array.AsReadOnly(inputGenerators);
        _minimalGenerators = Array.AsReadOnly(minimalGenerators);
        _aperySet = Array.AsReadOnly(aperySet);
        _gaps = Array.AsReadOnly(gaps);
        _pseudoFrobeniusNumbers = Array.AsReadOnly(pseudoFrobeniusNumbers);
        _fundamentalGaps = Array.AsReadOnly(fundamentalGaps);
        Multiplicity = multiplicity;
        FrobeniusNumber = frobeniusNumber;
        Conductor = conductor;
        Genus = genus;
    }

    /// <summary>Sorted distinct user-supplied generators.</summary>
    public IReadOnlyList<long> InputGenerators => _inputGenerators;

    /// <summary>The unique minimal generating set, in increasing order.</summary>
    public IReadOnlyList<long> MinimalGenerators => _minimalGenerators;

    /// <summary>
    /// Apéry elements indexed by their residue modulo Multiplicity:
    /// AperySet[r] is the least element of S congruent to r (mod m).
    /// </summary>
    public IReadOnlyList<long> AperySet => _aperySet;
    public IReadOnlyList<long> Gaps => _gaps;
    public IReadOnlyList<long> PseudoFrobeniusNumbers => _pseudoFrobeniusNumbers;
    public IReadOnlyList<long> FundamentalGaps => _fundamentalGaps;
    public long Type => _pseudoFrobeniusNumbers.Count;

    /// <summary>Evaluates the seven research-defined structural classes.</summary>
    public NumericalSemigroupClassifications Classifications => NumericalSemigroupClassifier.Classify(this);

    /// <summary>Computes the D'Anna type sequence and its gap-by-gap filtration trace.</summary>
    public TypeSequenceResult TypeSequence => TypeSequenceCalculator.Calculate(this);

    public long Multiplicity { get; }
    public long FrobeniusNumber { get; }
    public long Conductor { get; }
    public long Genus { get; }

    /// <summary>Number of semigroup elements in the interval [0, F].</summary>
    public long ElementCount => FrobeniusNumber < 0 ? 0 : FrobeniusNumber + 1 - Genus;

    /// <summary>
    /// Number of small elements, meaning elements less than or equal to the
    /// conductor, following GAP/NumericalSgps.
    /// </summary>
    public long SmallElementCount => Conductor + 1 - Genus;

    /// <summary>Creates a numerical semigroup from positive integer generators.</summary>
    public static NumericalSemigroupCore Create(IEnumerable<long> generators)
    {
        ArgumentNullException.ThrowIfNull(generators);

        var input = generators.ToArray();
        if (input.Length == 0)
            throw new ArgumentException("At least one generator is required.", nameof(generators));

        if (input.Any(value => value <= 0))
            throw new ArgumentOutOfRangeException(nameof(generators), "All generators must be positive integers.");

        Array.Sort(input);
        input = input.Distinct().ToArray();

        var gcd = input.Aggregate(0L, GreatestCommonDivisor);
        if (gcd != 1)
            throw new ArgumentException(
                $"The gcd of all generators must be 1. Actual gcd: {gcd}.",
                nameof(generators));

        var multiplicity = input[0];
        if (multiplicity > Array.MaxLength)
            throw new ArgumentOutOfRangeException(
                nameof(generators),
                $"Multiplicity {multiplicity} is too large to materialize an Apéry set.");

        var calculation = AperySetCalculator.Calculate(input);
        var apery = calculation.Elements;

        // Apéry formulas:
        // F(S) = max(Ap(S,m)) - m
        // g(S) = (sum(Ap(S,m)) / m) - (m-1)/2
        var frobenius = checked(apery.Max() - multiplicity);
        var conductor = checked(frobenius + 1);

        long aperySum = 0;
        foreach (var value in apery)
            aperySum = checked(aperySum + value);

        // Divide before multiplying to avoid an unnecessary intermediate overflow.
        var left = multiplicity;
        var right = multiplicity - 1;
        if (left % 2 == 0)
            left /= 2;
        else
            right /= 2;

        var triangularTerm = checked(left * right);
        var genusNumerator = checked(aperySum - triangularTerm);

        if (genusNumerator % multiplicity != 0)
            throw new InvalidOperationException("The Apéry genus formula did not produce an integer.");

        var genus = genusNumerator / multiplicity;

        var invariants = NumericalSemigroupInvariants.Calculate(
            apery, calculation.MinimalGenerators, multiplicity, frobenius);

        if (invariants.Gaps.LongLength != genus)
            throw new InvalidOperationException("The Apéry genus and enumerated gap count disagree.");

        return new NumericalSemigroupCore(
            input,
            calculation.MinimalGenerators,
            apery,
            invariants.Gaps,
            invariants.PseudoFrobeniusNumbers,
            invariants.FundamentalGaps,
            multiplicity,
            frobenius,
            conductor,
            genus);
    }

    public long GetAperyElement(long residue)
    {
        if (residue < 0 || residue >= Multiplicity)
            throw new ArgumentOutOfRangeException(
                nameof(residue),
                $"Residue must be between 0 and {Multiplicity - 1}.");

        return _aperySet[(int)residue];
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
