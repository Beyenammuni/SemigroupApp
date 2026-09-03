using MediatR;
using SemigroupApp.Application.Common.Interfaces;

namespace SemigroupApp.Application.Admin.Users.Commands.ChangeUserRole;

public sealed class ChangeUserRoleCommandHandler(
    IUserRepository userRepository)
    : IRequestHandler<ChangeUserRoleCommand, bool>
{
    public async Task<bool> Handle(
        ChangeUserRoleCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(
            request.UserId,
            cancellationToken);

        if (user is null)
        {
            return false;
        }

        var role = request.Role.Trim();

        if (role != "User" && role != "Admin")
        {
            throw new InvalidOperationException(
                "Geçersiz rol.");
        }

        user.Role = role;

        return await userRepository.UpdateAsync(
            user,
            cancellationToken);
    }
}