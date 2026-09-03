using MediatR;
using SemigroupApp.Application.DTOs;

namespace SemigroupApp.Application.Calculations.Queries.GetCalculationById;

public sealed record GetCalculationByIdQuery(
    int CalculationId)
    : IRequest<CalculationHistoryDto?>;