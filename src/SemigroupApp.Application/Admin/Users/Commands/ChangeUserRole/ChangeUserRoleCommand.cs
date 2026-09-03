using MediatR;

namespace SemigroupApp.Application.Admin.Users.Commands.ChangeUserRole;

public sealed record ChangeUserRoleCommand(
    int UserId,
    string Role
) : IRequest<bool>;