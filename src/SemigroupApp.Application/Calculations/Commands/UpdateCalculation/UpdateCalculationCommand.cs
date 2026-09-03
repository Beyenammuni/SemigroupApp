using MediatR;
using SemigroupApp.Application.DTOs;

namespace SemigroupApp.Application.Calculations.Commands.UpdateCalculation;

public sealed record UpdateCalculationCommand(
    int CalculationId,
    int[] Generators
) : IRequest<CalculationResultDto?>;
