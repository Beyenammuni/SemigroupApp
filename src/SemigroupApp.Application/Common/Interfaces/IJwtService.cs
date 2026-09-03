namespace SemigroupApp.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(int userId, string email, string role);
}