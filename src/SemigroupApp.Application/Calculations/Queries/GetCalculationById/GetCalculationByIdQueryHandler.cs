using System.Text.Json;
using MediatR;
using SemigroupApp.Application.Calculations;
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

        var generators = JsonSerializer.Deserialize<int[]>(calculation.GeneratorsJson)
            ?? Array.Empty<int>();
        return CalculationResultMapper.CalculationValues.Calculate(generators)
            .ToHistoryDto(calculation);
    }
}
