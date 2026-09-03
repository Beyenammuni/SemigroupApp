
using MediatR;
using SemigroupApp.Application.Calculations.Engine;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Application.DTOs;

namespace SemigroupApp.Application.Calculations.Commands.UpdateCalculation;

public sealed class UpdateCalculationCommandHandler(
    ICurrentUserService currentUser,
    ICalculationRepository calculationRepository)
    : IRequestHandler<UpdateCalculationCommand, CalculationResultDto?>
{
    public async Task<CalculationResultDto?> Handle(
        UpdateCalculationCommand request,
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

        var engine = new SemigroupEngine();

        engine.Generate(request.Generators);

        calculation.GeneratorsJson =
            System.Text.Json.JsonSerializer.Serialize(
                engine.Generators);

        calculation.FrobeniusNumber =
            engine.FrobeniusNumber;

        calculation.ElementCount =
            engine.ElementCount;

        calculation.GapCount =
            engine.GapCount;

        calculation.FundamentalGapCount =
            engine.FundamentalGapCount;

        calculation.SmallElementCount =
            engine.SmallElementCount;

        calculation.IsSymmetric =
            engine.IsSymmetric;

        calculation.IsPseudoSymmetric =
            engine.IsPseudoSymmetric;

        calculation.IsArf =
            engine.IsArf ?? false;

        await calculationRepository.UpdateAsync(
            calculation,
            cancellationToken);

        return new CalculationResultDto(
            engine.Generators,
            engine.FrobeniusNumber,
            engine.ElementCount,
            engine.GapCount,
            engine.FundamentalGapCount,
            engine.SmallElementCount,
            engine.IsSymmetric,
            engine.IsPseudoSymmetric,
            engine.IsArf);
    }
}

