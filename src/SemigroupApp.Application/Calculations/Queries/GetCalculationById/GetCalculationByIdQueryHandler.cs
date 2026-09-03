using System.Text.Json;
using MediatR;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Application.DTOs;

namespace SemigroupApp.Application.Calculations.Queries.GetCalculationById;

public sealed class GetCalculationByIdQueryHandler(
    ICurrentUserService currentUser,
    ICalculationRepository calculationRepository)
    : IRequestHandler<GetCalculationByIdQuery, CalculationHistoryDto?>
{
    public async Task<CalculationHistoryDto?> Handle(
        GetCalculationByIdQuery request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        var calculation =
            await calculationRepository.GetByIdAndUserIdAsync(
                request.CalculationId,
                userId,
                cancellationToken);

        if (calculation is null)
        {
            return null;
        }

        return new CalculationHistoryDto(
            calculation.Id,
            JsonSerializer.Deserialize<int[]>(
                calculation.GeneratorsJson)
                ?? Array.Empty<int>(),
            calculation.FrobeniusNumber,
            calculation.ElementCount,
            calculation.GapCount,
            calculation.FundamentalGapCount,
            calculation.SmallElementCount,
            calculation.IsSymmetric,
            calculation.IsPseudoSymmetric,
            calculation.IsArf,
            calculation.CreatedAt);
    }
}