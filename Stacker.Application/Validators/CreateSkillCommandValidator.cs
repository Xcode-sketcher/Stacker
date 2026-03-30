using Stacker.Application.Commands.CreateSkill;
using FluentValidation;

namespace Stacker.Application.Validators;

public class CreateSkillCommandValidator : AbstractValidator<CreateSkillCommand>
{
	public CreateSkillCommandValidator()
	{
		RuleFor(x => x.Description)
			.NotEmpty().WithMessage("A descrição da habilidade é obrigatória.")
			.MaximumLength(100).WithMessage("A descrição da habilidade deve ter no máximo 100 caracteres.");
	}
}

