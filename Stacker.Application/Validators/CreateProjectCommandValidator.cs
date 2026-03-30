using Stacker.Application.Commands.CreateProject;
using FluentValidation;

namespace Stacker.Application.Validators;

public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
	public CreateProjectCommandValidator()
	{
		RuleFor(x => x.Title)
			.NotEmpty().WithMessage("O título do projeto é obrigatório.")
			.MaximumLength(50).WithMessage("O título do projeto deve ter no máximo 50 caracteres.");

		RuleFor(x => x.Description)
			.NotEmpty().WithMessage("A descrição do projeto é obrigatória.")
			.MaximumLength(500).WithMessage("A descrição do projeto deve ter no máximo 500 caracteres.");

		RuleFor(x => x.IdClient)
			.GreaterThan(0).WithMessage("O cliente do projeto deve ser informado.");

		RuleFor(x => x.IdFreelancer)
			.GreaterThan(0).WithMessage("O freelancer do projeto deve ser informado.");

		RuleFor(x => x.TotalCost)
			.GreaterThan(0).WithMessage("O custo total do projeto deve ser maior que zero.");
	}
}

