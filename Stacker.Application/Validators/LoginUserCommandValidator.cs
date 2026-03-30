using Stacker.Application.Commands.LoginUser;
using FluentValidation;

namespace Stacker.Application.Validators;

public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
{
	public LoginUserCommandValidator()
	{
		RuleFor(x => x.Email)
			.NotEmpty().WithMessage("O e-mail é obrigatório.")
			.EmailAddress().WithMessage("Informe um e-mail válido.");

		RuleFor(x => x.Password)
			.NotEmpty().WithMessage("A senha é obrigatória.");
	}
}

