
using MediatR;
using SemigroupApp.Application.Calculations;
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

        var result = CalculationResultMapper.CalculationValues.Calculate(request.Generators);
        result.ApplyTo(calculation);

        await calculationRepository.UpdateAsync(
            calculation,
            cancellationToken);

        return result.ToResultDto();
    }
}

