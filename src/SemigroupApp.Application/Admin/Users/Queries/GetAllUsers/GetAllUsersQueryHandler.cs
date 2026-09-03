using MediatR;
using SemigroupApp.Application.Admin.Users.DTOs;
using SemigroupApp.Application.Common.Interfaces;

namespace SemigroupApp.Application.Admin.Users.Queries.GetAllUsers;

public sealed class GetAllUsersQueryHandler(
    IUserRepository userRepository)
    : IRequestHandler<
        GetAllUsersQuery,
        IReadOnlyList<AdminUserDto>>
{
    public async Task<IReadOnlyList<AdminUserDto>> Handle(
        GetAllUsersQuery request,
        CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllAsync(
            cancellationToken);

        return users
            .Select(user => new AdminUserDto(
                user.Id,
                user.FullName,
                user.Email,
                user.Role,
                user.CreatedAt))
            .ToList();
    }
}