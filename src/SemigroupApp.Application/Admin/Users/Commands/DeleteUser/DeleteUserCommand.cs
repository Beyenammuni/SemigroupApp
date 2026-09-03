using MediatR;

namespace SemigroupApp.Application.Admin.Users.Commands.DeleteUser;

public sealed record DeleteUserCommand(
    int UserId
) : IRequest<bool>;