using MediatR;
using SemigroupApp.Application.Admin.Statistics.DTOs;

namespace SemigroupApp.Application.Admin.Statistics.Queries.GetStatistics;

public sealed record GetAdminStatisticsQuery
    : IRequest<AdminStatisticsDto>;