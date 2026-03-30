using Stacker.Application.Commands.UpdateSkill;
using FluentValidation;

namespace Stacker.Application.Validators;

public class UpdateSkillCommandValidator : AbstractValidator<UpdateSkillCommand>
{
	public UpdateSkillCommandValidator()
	{
		RuleFor(x => x.Id)
			.GreaterThan(0).WithMessage("O identificador da habilidade deve ser maior que zero.");

		RuleFor(x => x.Description)
			.NotEmpty().WithMessage("A descrição da habilidade é obrigatória.")
			.MaximumLength(100).WithMessage("A descrição da habilidade deve ter no máximo 100 caracteres.");
	}
}

