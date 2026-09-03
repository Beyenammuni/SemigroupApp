using MediatR;

namespace SemigroupApp.Application.Calculations.Commands.DeleteCalculation;

public sealed record DeleteCalculationCommand(
    int CalculationId)
    : IRequest<bool>;