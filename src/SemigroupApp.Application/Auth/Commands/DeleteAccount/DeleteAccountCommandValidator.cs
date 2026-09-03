using FluentValidation;

namespace SemigroupApp.Application.Auth.Commands.DeleteAccount;

public sealed class DeleteAccountCommandValidator
    : AbstractValidator<DeleteAccountCommand>
{
    public DeleteAccountCommandValidator()
    {
        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Şifre gerekli.");
    }
}
