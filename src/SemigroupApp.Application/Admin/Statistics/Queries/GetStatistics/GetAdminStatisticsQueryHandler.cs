using MediatR;
using SemigroupApp.Application.Admin.Statistics.DTOs;
using SemigroupApp.Application.Common.Interfaces;

namespace SemigroupApp.Application.Admin.Statistics.Queries.GetStatistics;

public sealed class GetAdminStatisticsQueryHandler(
    IUserRepository userRepository,
    ICalculationRepository calculationRepository)
    : IRequestHandler<
        GetAdminStatisticsQuery,
        AdminStatisticsDto>
{
    public async Task<AdminStatisticsDto> Handle(
        GetAdminStatisticsQuery request,
        CancellationToken cancellationToken)
    {
        var totalUsers = await userRepository.GetCountAsync(
            cancellationToken);

        var totalCalculations =
            await calculationRepository.GetCountAsync(
                cancellationToken);

        var calculationsToday =
            await calculationRepository.GetCountCreatedTodayAsync(
                cancellationToken);

        return new AdminStatisticsDto(
            totalUsers,
            totalCalculations,
            calculationsToday);
    }
}