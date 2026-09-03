using MediatR;
using SemigroupApp.Application.Common.Interfaces;

namespace SemigroupApp.Application.Calculations.Commands.DeleteCalculation;

public sealed class DeleteCalculationCommandHandler(
    ICurrentUserService currentUser,
    ICalculationRepository calculationRepository)
    : IRequestHandler<DeleteCalculationCommand, bool>
{
    public async Task<bool> Handle(
        DeleteCalculationCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        return await calculationRepository.DeleteAsync(
            request.CalculationId,
            userId,
            cancellationToken);
    }
}