using Stacker.Application.Commands.UpdateProject;
using FluentValidation;

namespace Stacker.Application.Validators;

public class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
{
	public UpdateProjectCommandValidator()
	{
		RuleFor(x => x.Id)
			.GreaterThan(0).WithMessage("O identificador do projeto deve ser maior que zero.");

		RuleFor(x => x.Title)
			.NotEmpty().WithMessage("O título do projeto é obrigatório.")
			.MaximumLength(50).WithMessage("O título do projeto deve ter no máximo 50 caracteres.");

		RuleFor(x => x.Description)
			.NotEmpty().WithMessage("A descrição do projeto é obrigatória.")
			.MaximumLength(500).WithMessage("A descrição do projeto deve ter no máximo 500 caracteres.");

		RuleFor(x => x.TotalCost)
			.GreaterThan(0).WithMessage("O custo total do projeto deve ser maior que zero.");
	}
}

