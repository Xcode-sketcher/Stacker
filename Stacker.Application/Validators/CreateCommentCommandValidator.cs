using Stacker.Application.Commands.CreateComment;
using FluentValidation;

namespace Stacker.Application.Validators;

public class CreateCommentCommandValidator : AbstractValidator<CreateCommentCommand>
{
    public CreateCommentCommandValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("O comentário é obrigatório.")
            .MaximumLength(500).WithMessage("O comentário deve ter no máximo 500 caracteres.");

        RuleFor(x => x.IdProject)
            .GreaterThan(0).WithMessage("O projeto do comentário deve ser informado.");

        RuleFor(x => x.IdUser)
            .GreaterThan(0).WithMessage("O usuário do comentário deve ser informado.");
    }
}

