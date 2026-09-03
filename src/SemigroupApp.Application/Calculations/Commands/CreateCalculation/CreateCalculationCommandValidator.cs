using FluentValidation;

namespace SemigroupApp.Application.Calculations.Commands.CreateCalculation;

public sealed class CreateCalculationCommandValidator
: AbstractValidator<CreateCalculationCommand>
{
    public CreateCalculationCommandValidator()
    {
        RuleFor(x => x.Generators)
        .NotNull()
        .NotEmpty()
        .WithMessage("En az bir Üreteç gereklidir");

    RuleForEach(x => x.Generators)
        .GreaterThan(0)
        .WithMessage("Üreteçler pozitif tamsayılar olmalıdır.");
    }

}
