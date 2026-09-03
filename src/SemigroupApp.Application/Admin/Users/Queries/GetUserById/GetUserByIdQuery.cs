using MediatR;
using SemigroupApp.Application.Admin.Users.DTOs;

namespace SemigroupApp.Application.Admin.Users.Queries.GetUserById;

public sealed record GetAdminUserByIdQuery(
    int UserId
) : IRequest<AdminUserDto?>;