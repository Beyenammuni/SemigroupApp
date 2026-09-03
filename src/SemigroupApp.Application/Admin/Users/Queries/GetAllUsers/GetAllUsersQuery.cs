using MediatR;
using SemigroupApp.Application.Admin.Users.DTOs;

namespace SemigroupApp.Application.Admin.Users.Queries.GetAllUsers;

public sealed record GetAllUsersQuery
    : IRequest<IReadOnlyList<AdminUserDto>>;