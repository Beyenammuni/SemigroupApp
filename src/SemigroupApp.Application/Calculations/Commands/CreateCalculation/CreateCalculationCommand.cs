using MediatR;
using SemigroupApp.Application.DTOs;

namespace SemigroupApp.Application.Calculations.Commands.CreateCalculation;
public sealed record CreateCalculationCommand(
int[] Generators
) : IRequest<CalculationResultDto>;