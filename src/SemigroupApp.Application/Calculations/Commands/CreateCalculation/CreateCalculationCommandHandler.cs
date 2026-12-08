using MediatR;
using SemigroupApp.Application.Calculations;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Application.DTOs;
using SemigroupApp.Domain.Models;

namespace SemigroupApp.Application.Calculations.Commands.CreateCalculation;

public sealed class CreateCalculationCommandHandler(
    ICurrentUserService currentUser,
    ICalculationRepository calculationRepository)
    : IRequestHandler<CreateCalculationCommand, CalculationResultDto>
{
    public async Task<CalculationResultDto> Handle(
        CreateCalculationCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        var result = CalculationResultMapper.CalculationValues.Calculate(request.Generators);

        var calculation = new Calculation
        {
            UserId = userId,

            CreatedAt = DateTime.UtcNow
        };
        result.ApplyTo(calculation);

        await calculationRepository.AddAsync(
            calculation,
            cancellationToken);

        return result.ToResultDto();
    }
}
