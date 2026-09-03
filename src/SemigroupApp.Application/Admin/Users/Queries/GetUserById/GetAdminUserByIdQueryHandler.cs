using MediatR;
using SemigroupApp.Application.Admin.Users.DTOs;
using SemigroupApp.Application.Common.Interfaces;

namespace SemigroupApp.Application.Admin.Users.Queries.GetUserById;

public sealed class GetAdminUserByIdQueryHandler(
    IUserRepository userRepository)
    : IRequestHandler<
        GetAdminUserByIdQuery,
        AdminUserDto?>
{
    public async Task<AdminUserDto?> Handle(
        GetAdminUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(
            request.UserId,
            cancellationToken);

        if (user is null)
        {
            return null;
        }

        return new AdminUserDto(
            user.Id,
            user.FullName,
            user.Email,
            user.Role,
            user.CreatedAt);
    }
}