using MediatR;
using SemigroupApp.Application.Calculations.Engine;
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

        var engine = new SemigroupEngine();

        engine.Generate(request.Generators);

        var calculation = new Calculation
        {
            UserId = userId,

            GeneratorsJson = System.Text.Json.JsonSerializer.Serialize(
                engine.Generators),

            FrobeniusNumber = engine.FrobeniusNumber,
            ElementCount = engine.ElementCount,
            GapCount = engine.GapCount,
            FundamentalGapCount = engine.FundamentalGapCount,
            SmallElementCount = engine.SmallElementCount,
            IsSymmetric = engine.IsSymmetric,
            IsPseudoSymmetric = engine.IsPseudoSymmetric,
            IsArf = engine.IsArf ?? false,

            CreatedAt = DateTime.UtcNow
        };

        await calculationRepository.AddAsync(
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