using MediatR;
using SemigroupApp.Application.Admin.Calculations.DTOs;

namespace SemigroupApp.Application.Admin.Calculations.Queries.GetAllCalculations;

public sealed record GetAllCalculationsQuery
    : IRequest<IReadOnlyList<AdminCalculationDto>>;
