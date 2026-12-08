using System.Text.Json;
using MediatR;
using SemigroupApp.Application.Calculations;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Application.DTOs;

namespace SemigroupApp.Application.Calculations.Queries.GetMyHistory;

public sealed class GetMyHistoryQueryHandler(
    ICurrentUserService currentUser,
    ICalculationRepository calculationRepository)
    : IRequestHandler<GetMyHistoryQuery, IReadOnlyList<CalculationHistoryDto>>
{
    public async Task<IReadOnlyList<CalculationHistoryDto>> Handle(
        GetMyHistoryQuery request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        var calculations =
            await calculationRepository.GetByUserIdAsync(userId,
                cancellationToken);

        return calculations
            .Select(c => CalculationResultMapper.CalculationValues
                .Calculate(JsonSerializer.Deserialize<int[]>(c.GeneratorsJson) ?? [])
                .ToHistoryDto(c))
            .ToList();
    }
}
