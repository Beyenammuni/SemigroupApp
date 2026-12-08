using System.Text.Json;
using MediatR;
using SemigroupApp.Application.Admin.Calculations.DTOs;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Application.Calculations;

namespace SemigroupApp.Application.Admin.Calculations.Queries.GetAllCalculations;

public sealed class GetAllCalculationsQueryHandler(
    ICalculationRepository calculationRepository)
    : IRequestHandler<
        GetAllCalculationsQuery,
        IReadOnlyList<AdminCalculationDto>>
{
    public async Task<IReadOnlyList<AdminCalculationDto>> Handle(
        GetAllCalculationsQuery request,
        CancellationToken cancellationToken)
    {
        var calculations =
            await calculationRepository.GetAllAsync(
                cancellationToken);

        return calculations
            .Select(c => CalculationResultMapper.CalculationValues
                .Calculate(JsonSerializer.Deserialize<int[]>(c.GeneratorsJson) ?? [])
                .ToAdminDto(c))
            .ToList();
    }
}
