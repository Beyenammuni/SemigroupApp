using MediatR;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Domain.Models;

namespace SemigroupApp.Application.Auth.Commands.Register;

public sealed class RegisterCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher)
    : IRequestHandler<RegisterCommand, int>
{
    public async Task<int> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        var username = request.Username.Trim().ToLowerInvariant();

        var email = request.Email.Trim().ToLowerInvariant();

        var exists = await userRepository.ExistsByEmailAsync(
            email,
            cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException(
                "E-Posta zaten kayıtlı.");
        }

        var user = new User
        {
            Username = username,
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = passwordHasher.Hash(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        await userRepository.AddAsync(
            user,
            cancellationToken);

        return user.Id;
    }
}
