using System.Text.Json;
using MediatR;
using SemigroupApp.Application.Admin.Calculations.DTOs;
using SemigroupApp.Application.Common.Interfaces;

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
            .Select(c => new AdminCalculationDto(
                c.Id,
                c.UserId,
                c.User.Email,
                c.User.FullName,
                JsonSerializer.Deserialize<int[]>(
                    c.GeneratorsJson) ?? [],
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
