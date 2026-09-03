

namespace SemigroupApp.Domain.Models
{

    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Username { get; set; } = null!;

        public string Email { get; set; } = null!;
        public string Role { get; set; } = "User";
        public string PasswordHash { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; }
    = new List<RefreshToken>();

        public ICollection<Calculation> Calculations { get; set; }
            = new List<Calculation>();
        public ICollection<PasswordResetToken> PasswordResetTokens { get; set; } = new List<PasswordResetToken>();
    }
}
