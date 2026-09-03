namespace SemigroupApp.Domain.Models;

public class Calculation
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string GeneratorsJson { get; set; } = null!;

    public int FrobeniusNumber { get; set; }

    public int ElementCount { get; set; }

    public int GapCount { get; set; }

    public int FundamentalGapCount { get; set; }

    public int SmallElementCount { get; set; }

    public bool IsSymmetric { get; set; }

    public bool IsPseudoSymmetric { get; set; }

    public bool IsArf { get; set; }

    public DateTime CreatedAt { get; set; }
}