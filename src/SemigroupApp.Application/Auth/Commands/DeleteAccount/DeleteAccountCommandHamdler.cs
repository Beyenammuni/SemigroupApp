using MediatR;
using SemigroupApp.Application.Common.Interfaces;

namespace SemigroupApp.Application.Auth.Commands.DeleteAccount;

public sealed class DeleteAccountCommandHandler(
    ICurrentUserService currentUser,
    IUserRepository userRepository,
    IPasswordHasher passwordHasher)
    : IRequestHandler<DeleteAccountCommand, bool>
{
    public async Task<bool> Handle(
        DeleteAccountCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        var user = await userRepository.GetByIdAsync(
            userId,
            cancellationToken);

        if (user is null)
        {
            return false;
        }

        var passwordValid = passwordHasher.Verify(
            request.Password,
            user.PasswordHash);

        if (!passwordValid)
        {
            return false;
        }

        return await userRepository.DeleteAsync(
            userId,
            cancellationToken);
    }
}