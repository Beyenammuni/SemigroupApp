using MediatR;
using SemigroupApp.Application.DTOs;

namespace SemigroupApp.Application.Calculations.Queries.GetMyHistory;

public sealed record GetMyHistoryQuery
    : IRequest<IReadOnlyList<CalculationHistoryDto>>;