using System.Text.Json;
using MediatR;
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
            .Select(c => new CalculationHistoryDto(
                c.Id,
                JsonSerializer.Deserialize<int[]>(c.GeneratorsJson)
                    ?? Array.Empty<int>(),
                c.FrobeniusNumber,
                c.ElementCount,
                c.GapCount,
                c.FundamentalGapCount,
                c.SmallElementCount,
                c.IsSymmetric,
                c.IsPseudoSymmetric,
                c.IsArf,
                c.CreatedAt))
            .ToList();
    }
}