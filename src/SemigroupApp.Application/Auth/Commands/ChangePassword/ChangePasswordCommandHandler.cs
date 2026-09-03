using MediatR;
using SemigroupApp.Application.Common.Interfaces;

namespace SemigroupApp.Application.Auth.Commands.ChangePassword;

public sealed class ChangePasswordCommandHandler(
    ICurrentUserService currentUser,
    IUserRepository userRepository,
    IPasswordHasher passwordHasher)
    : IRequestHandler<ChangePasswordCommand, bool>
{
    public async Task<bool> Handle(
        ChangePasswordCommand request,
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
            request.OldPassword,
            user.PasswordHash);

        if (!passwordValid)
        {
            return false;
        }

        user.PasswordHash =
            passwordHasher.Hash(request.NewPassword);

        return await userRepository.UpdateAsync(
            user,
            cancellationToken);
    }
}