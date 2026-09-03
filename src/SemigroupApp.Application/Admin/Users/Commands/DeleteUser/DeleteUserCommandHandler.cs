using MediatR;
using SemigroupApp.Application.Common.Interfaces;

namespace SemigroupApp.Application.Admin.Users.Commands.DeleteUser;

public sealed class DeleteUserCommandHandler(
    IUserRepository userRepository,
    ICurrentUserService currentUser)
    : IRequestHandler<DeleteUserCommand, bool>
{
    public async Task<bool> Handle(
        DeleteUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(
            request.UserId,
            cancellationToken);

        if (user is null)
        {
            return false;
        }

        if (user.Id == currentUser.UserId)
        {
            throw new InvalidOperationException(
                "Admin kendi hesabını silemez.");
        }

        return await userRepository.DeleteAsync(
            request.UserId,
            cancellationToken);
    }
}